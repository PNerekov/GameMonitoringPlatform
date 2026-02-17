using AutoMapper;
using Contracts.Dtos.Game;
using Contracts.Dtos.GameType;
using Contracts.Dtos.Genre;
using Contracts.Dtos.Review;
using Contracts.Dtos.User;
using WebAPI.Models;
using System.Linq;

namespace WebAPI.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // GameType
        CreateMap<GameType, GameTypeDto>();
        CreateMap<GameTypeCreateDto, GameType>();
        CreateMap<GameTypeUpdateDto, GameType>();

        // Genre
        CreateMap<Genre, GenreDto>();
        CreateMap<GenreCreateDto, Genre>();
        CreateMap<GenreUpdateDto, Genre>();

        // Game (list)
        CreateMap<Game, GameListItemDto>()
            .ForMember(d => d.GameType, m => m.MapFrom(s => s.GameType.Name))
            .ForMember(d => d.Genres, m => m.MapFrom(s => s.Genres.Select(gg => gg.Name)))
            .ForMember(d => d.CoverImageUrl, m => m.MapFrom(s => s.CoverImageUrl));

        // Game 
        CreateMap<Game, GameDetailsDto>()
            .IncludeBase<Game, GameListItemDto>();

        // Create -> Game 
        CreateMap<GameCreateDto, Game>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.UpdatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.Genres, o => o.Ignore()); // M:N handled manually

        // Update -> Game (map onto existing entity; keep CreatedAt; refresh UpdatedAt)
        CreateMap<GameUpdateDto, Game>()
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.Genres, o => o.Ignore()); // M:N handled manually

        // Review
        CreateMap<Review, ReviewListItemDto>()
            .ForMember(d => d.GamerName, m => m.MapFrom(s => s.Gamer.Username))
            .ForMember(d => d.GameName, m => m.MapFrom(s => s.Game.Name));

        // User profile
        CreateMap<Gamer, UserProfileDto>()
            .ForMember(d => d.Username, m => m.MapFrom(s => s.Username));
    }
}
