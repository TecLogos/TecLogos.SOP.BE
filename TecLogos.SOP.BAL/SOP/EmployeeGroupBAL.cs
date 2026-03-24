using Microsoft.Extensions.Logging;
using TecLogos.SOP.DAL.SOP;
using TecLogos.SOP.WebModel.SOP;
using Data = TecLogos.SOP.DataModel.SOP;
using Web = TecLogos.SOP.WebModel.SOP;

namespace TecLogos.SOP.BAL.SOP
{
    public interface IEmployeeGroupBAL
    {
        Task<List<Web.EmployeeGroup>> GetAll();
        Task<Web.EmployeeGroup?> Get(Guid id);
        Task<Guid> Create(Web.EmployeeGroup lag, Guid u);
        Task<bool> Update(Web.EmployeeGroup lag, Guid u);
        Task<bool> Delete(Guid id, Guid u);
        Task<Guid> CreateWithMembers(EmployeeGroupWithMembers model, Guid userId);
    }

    public class EmployeeGroupBAL : IEmployeeGroupBAL
    {
        private readonly IEmployeeGroupDAL _dal;
        private readonly IEGDetailDAL _egDetailDAL;

        private readonly ILogger<EmployeeGroupBAL> _logger;

        public EmployeeGroupBAL(
            IEmployeeGroupDAL dal,
            IEGDetailDAL egDetailDAL,
            ILogger<EmployeeGroupBAL> logger)
        {
            _dal = dal;
            _egDetailDAL = egDetailDAL;
            _logger = logger;
        }

        // GET ALL
        public async Task<List<Web.EmployeeGroup>> GetAll()
        {
            var dataList = await _dal.GetAll();

            return dataList.Select(MapToWeb).ToList();
        }

        // GET BY ID
        public async Task<Web.EmployeeGroup?> Get(Guid id)
        {
            var data = await _dal.GetById(id);
            if (data == null) return null;

            return MapToWeb(data);
        }

        // CREATE
        public async Task<Guid> Create(Web.EmployeeGroup model, Guid userId)
        {
            var data = MapToData(model);
            return await _dal.Create(data, userId);
        }

        // UPDATE
        public async Task<bool> Update(Web.EmployeeGroup model, Guid userId)
        {
            var data = MapToData(model);
            return await _dal.Update(data, userId);
        }

        // DELETE (no mapping needed)
        public Task<bool> Delete(Guid id, Guid userId)
            => _dal.Delete(id, userId);

        public async Task<Guid> CreateWithMembers(EmployeeGroupWithMembers model, Guid userId)
        {
            // 1. Create group
            var groupId = await _dal.Create(new Data.EmployeeGroup
            {
                Name = model.Name
            }, userId);

            // 2. Add members
            if (model.EmployeeIds != null && model.EmployeeIds.Any())
            {
                foreach (var empId in model.EmployeeIds)
                {
                    await _egDetailDAL.Create(new DataModel.SOP.EGDetail
                    {
                        EmployeeGroupID = groupId,
                        EmployeeID = empId
                    }, userId);
                }
            }

            if (model.EmployeeIds == null || !model.EmployeeIds.Any())
            {
                _logger.LogWarning("No employees passed while creating group");
            }

            return groupId;
        }

        // MAPPING FUNCTIONS

        private static Web.EmployeeGroup MapToWeb(Data.EmployeeGroup d)
        {
            return new Web.EmployeeGroup
            {
                ID = d.ID,
                Name = d.Name,
            };
        }

        private static Data.EmployeeGroup MapToData(Web.EmployeeGroup w)
        {
            return new Data.EmployeeGroup
            {
                ID = w.ID,
                Name = w.Name
            };
        }
    }
}
