using Application.Interfaces.Services;
using Application.ViewModels.BattleshipVMs;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApp.Controllers
{
    [Authorize]
    public class BattleshipController : Controller
    {
        private readonly IBattleshipService _battleshipService;

        public BattleshipController(IBattleshipService battleshipService)
        {
            _battleshipService = battleshipService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var activeMatches = await _battleshipService.GetActiveMatchesAsync(userId);
            var historyMatches = await _battleshipService.GetHistoryMatchesAsync(userId);

            var vm = new BattleshipIndexVM();

            // Mapeamos los DTOs recibidos a los ViewModels de la vista
            vm.ActiveMatches = activeMatches.Select(m => new MatchItemVM
            {
                Id = m.Id,
                OpponentName = m.OpponentName,
                StartedAt = m.StartedAt,
                DurationHours = m.DurationHours
            }).ToList();

            vm.HistoryMatches = historyMatches.Select(m => new MatchItemVM
            {
                Id = m.Id,
                OpponentName = m.OpponentName,
                StartedAt = m.StartedAt,
                FinishedAt = m.FinishedAt.Value,
                DurationHours = m.DurationHours,
                Result = m.Result,
                Winner = m.WinnerName
            }).ToList();

            vm.TotalPlayed = vm.HistoryMatches.Count;
            vm.TotalWon = vm.HistoryMatches.Count(m => m.Winner == "Yo");
            vm.TotalLost = vm.TotalPlayed - vm.TotalWon;

            return View(vm);
        }

        public async Task<IActionResult> Create(string searchTerm)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // La lógica de filtrar amigos activos y sin partidas activas ya ocurre en el Servicio
            var availableFriends = await _battleshipService.GetAvailableFriendsForMatchAsync(userId, searchTerm);

            var vm = new CreateMatchVM { SearchTerm = searchTerm };

            vm.AvailableFriends = availableFriends.Select(f => new FriendSelectionVM
            {
                Id = f.Id,
                Username = f.Username,
                ProfilePicture = f.ProfilePicture
            }).ToList();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMatchVM vm)
        {
            if (string.IsNullOrEmpty(vm.SelectedFriendId)) return RedirectToAction(nameof(Create));

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                var matchId = await _battleshipService.CreateMatchAsync(userId, vm.SelectedFriendId);
                return RedirectToAction(nameof(PlaceShips), new { id = matchId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Create));
            }
        }

        public async Task<IActionResult> PlaceShips(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var match = await _battleshipService.GetByIdAsync(id);

            if (match == null || match.Status != MatchStatus.PlacingShips)
                return RedirectToAction(nameof(Play), new { id });

            var placed = await _battleshipService.GetPlacedShipsAsync(id, userId);
            if (placed.Count >= 5) return RedirectToAction(nameof(Play), new { id });

            var standardShips = new List<int> { 2, 3, 3, 4, 5 };
            foreach (var s in placed) standardShips.Remove(s.Size);

            var vm = new PlaceShipsVM { MatchId = id, RemainingShips = standardShips };
            foreach (var s in placed)
                vm.PlacedShips.Add(new ShipItemVM { Size = s.Size, StartX = s.StartX, StartY = s.StartY, Direction = s.Direction });

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitShip(Guid matchId, int shipSize, int startX, int startY, ShipDirection direction)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool success = await _battleshipService.PlaceShipAsync(matchId, userId, shipSize, startX, startY, direction);

            if (!success) TempData["Error"] = "Posición inválida. El barco se sale del tablero o choca con otro.";
            return RedirectToAction(nameof(PlaceShips), new { id = matchId });
        }

        public async Task<IActionResult> Play(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Regla de negocio de 48H requerida 
            await _battleshipService.CheckAbandonmentTimeoutAsync(id);

            var match = await _battleshipService.GetByIdAsync(id);
            if (match == null || match.Status == MatchStatus.Finished) return RedirectToAction(nameof(Index));

            var oppId = match.Player1Id.ToString() == userId ? match.Player2Id : match.Player1Id;
            var myShips = await _battleshipService.GetPlacedShipsAsync(id, userId);

            if (myShips == null || myShips.Count != 5)
            {
                return RedirectToAction("PlaceShips", new { id = id });
            }

            var oppShips = await _battleshipService.GetPlacedShipsAsync(id, oppId.ToString());

            var vm = new PlayBoardVM
            {
                MatchId = id,
                IsMyTurn = match.CurrentTurnPlayerId.ToString() == userId,
                OpponentIsReady = oppShips.Count == 5
            };

            var attacks = await _battleshipService.GetAttackBoardAsync(id, userId);
            foreach (var a in attacks)
                vm.MyAttacks.Add(new AttackItemVM { X = a.TargetX, Y = a.TargetY, IsHit = a.IsHit });

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Attack(Guid matchId, int x, int y)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {
                await _battleshipService.ExecuteAttackAsync(matchId, userId, x, y);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Play), new { id = matchId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Surrender(Guid matchId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _battleshipService.SurrenderAsync(matchId, userId);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> MatchResult(Guid id, string mode = "MyAttacks")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Verificamos si la partida pertenece al historial del usuario
            var historyMatches = await _battleshipService.GetHistoryMatchesAsync(userId);
            var matchInfo = historyMatches.FirstOrDefault(m => m.Id == id);

            if (matchInfo == null)
                return RedirectToAction(nameof(Index));

            var match = await _battleshipService.GetByIdAsync(id);
            var oppId = match.Player1Id.ToString() == userId ? match.Player2Id : match.Player1Id;

            var vm = new MatchResultVM
            {
                MatchId = id,
                Mode = mode,
                OpponentName = matchInfo.OpponentName,
                Result = matchInfo.Result
            };

            // Lógica condicional según el tablero que el usuario quiera visualizar
            if (mode == "MyAttacks")
            {
                var attacks = await _battleshipService.GetAttackBoardAsync(id, userId);
                vm.Attacks = attacks.Select(a => new AttackItemVM { X = a.TargetX, Y = a.TargetY, IsHit = a.IsHit }).ToList();
            }
            else if (mode == "OpponentAttacks")
            {
                var attacks = await _battleshipService.GetAttackBoardAsync(id, oppId.ToString());
                vm.Attacks = attacks.Select(a => new AttackItemVM { X = a.TargetX, Y = a.TargetY, IsHit = a.IsHit }).ToList();
            }
            else if (mode == "MyShips")
            {
                var ships = await _battleshipService.GetPlacedShipsAsync(id, userId);
                var opponentAttacks = await _battleshipService.GetAttackBoardAsync(id, oppId.ToString());

                vm.Ships = ships.Select(s => new ShipItemVM { Size = s.Size, StartX = s.StartX, StartY = s.StartY, Direction = s.Direction }).ToList();
                vm.Attacks = opponentAttacks.Select(a => new AttackItemVM { X = a.TargetX, Y = a.TargetY, IsHit = a.IsHit }).ToList();
            }

            return View(vm);
        }
    }
}