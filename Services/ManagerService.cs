using api_microservices_manager.Data;
using api_microservices_manager.Interface;
using api_microservices_manager.Models;
using AutoMapper;

namespace api_microservices_manager.Services
{
    public class ManagerService : IManagerService
    {
        AppDBContext db;
        IMapper mapper;
        public ManagerService(AppDBContext db,IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }
        public async Task AddManager(ManagerDTO dto)
        {
            var data=mapper.Map<Manager>(dto);
            await db.managers.AddAsync(data);
            await db.SaveChangesAsync();
        }

        public async Task<ManagerDTO> FindmanagerById(int id)
        {
            var data= await db.managers.FindAsync(id);
            var mdata=mapper.Map<ManagerDTO>(data);
            return mdata;
        }
    }
}
