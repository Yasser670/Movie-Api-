using AutoMapper;
using MovieApi.DTO;
using MovieApi.Models;

namespace MovieApi.Helper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Movie, MovieDTO>()
                .ForMember(dest => dest.Poster, opt => opt.Ignore()); 

            CreateMap<MovieDTO, Movie>()
                .ForMember(dest => dest.Poster, opt => opt.Ignore()); 
        }
    }
}
