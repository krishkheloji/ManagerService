using api_microservices_manager.Models;

namespace api_microservices_manager.Interface
{
    public interface IManagerService
    {
        Task AddManager(ManagerDTO dto);
        Task<ManagerDTO> FindmanagerById(int id);
    }
}
