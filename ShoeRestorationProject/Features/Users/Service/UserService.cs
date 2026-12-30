using MapsterMapper;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Jwt.Service;
using ShoeRestorationProject.Features.Roles.Service;
using ShoeRestorationProject.Features.Users.DTO;
using ShoeRestorationProject.Infrastructure.Repositories;
using ShoeRestorationProject.Repositories;

namespace ShoeRestorationProject.Features.Users.Service;

public class UserService: IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRepository<User, int> _userRepository;
    private readonly IMapper _mapper;
    private readonly IRoleService _roleService;

    public UserService(IUnitOfWork unitOfWork, IJwtTokenService jwtTokenService,
        IRepository<User, int> userRepository, IMapper mapper,
        IRoleService roleService) 
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _userRepository = userRepository;
        _mapper = mapper;
        _roleService = roleService;
    }

    public async Task<IList<UserResponse>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync(x=>x.Role);
        return [.. users.Select(x => _mapper.Map<UserResponse>(x))];
    }

    public async Task<UserResponse> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetWhenAsync(x=> x.Id == id, x=> x.Role) ??
            throw new NotFoundException("User not found");

        var userDto = _mapper.Map<UserResponse>(user);
        
        return userDto;
    }

    // TODO
}