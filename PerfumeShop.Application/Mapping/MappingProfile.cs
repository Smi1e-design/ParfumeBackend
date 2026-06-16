using AutoMapper;
using PerfumeShop.Application.DTOs.Cart;
using PerfumeShop.Application.DTOs.Comments;
using PerfumeShop.Application.DTOs.Favorites;
using PerfumeShop.Application.DTOs.Orders;
using PerfumeShop.Application.DTOs.Users;
using PerfumeShop.Domain.Entities;

namespace PerfumeShop.Application.Mapping;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Brand, DTOs.Catalog.BrandDto>();
        CreateMap<Category, DTOs.Catalog.CategoryDto>();

        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role!.Name));

        CreateMap<User, UserProfileDto>()
            .IncludeBase<User, UserDto>()
            .ForMember(dest => dest.OrdersCount, opt => opt.MapFrom(src => src.Orders.Count))
            .ForMember(dest => dest.FavoritesCount, opt => opt.MapFrom(src => src.Favorites.Count));

        CreateMap<Comment, CommentDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => $"{src.User!.FirstName} {src.User!.LastName}"));

        CreateMap<Favorite, FavoriteDto>()
            .ForMember(dest => dest.PerfumeName, opt => opt.MapFrom(src => src.Perfume!.Name))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Perfume!.Brand!.Name))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Perfume!.Price))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Perfume!.ImageUrl));

        CreateMap<CartItem, CartItemDto>()
            .ForMember(dest => dest.PerfumeName, opt => opt.MapFrom(src => src.Perfume!.Name))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Perfume!.ImageUrl))
            .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.Perfume!.Price))
            .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.Perfume!.Price * src.Quantity));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.PerfumeName, opt => opt.MapFrom(src => src.Perfume!.Name));

        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => $"{src.User!.FirstName} {src.User!.LastName}"));

        CreateMap<Order, DTOs.Admin.OrderPreviewDto>()
            .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => $"{src.User!.FirstName} {src.User!.LastName}"))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
    }
}
