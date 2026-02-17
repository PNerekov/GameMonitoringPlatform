// WebApp/Models/HomeVm.cs
using System.Collections.Generic;
using Contracts.Dtos.Game;

namespace WebApp.Models
{
    public class HomeVm
    {
        public IEnumerable<GameListItemDto> Popular { get; set; } = new List<GameListItemDto>();
        public int GamesCount { get; set; }
        public int GenresCount { get; set; }
    }
}
