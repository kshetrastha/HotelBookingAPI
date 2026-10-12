using Dapper;
using hotelBooking.Application.Contracts.Persistence.Media;
using hotelBooking.Application.Exceptions;
using hotelBooking.Domain.Entities.Media.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Shared.CommonModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Media
{
    public class MediaRepository : RepositoryBase<FileDetail>, IMediaRepository
    {
        private readonly RepositoryContext _repositoryContext;
        public MediaRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<bool> AddOrUpdate(List<FileMapping> model)
        {
            foreach (var mapping in model)
            {
                var existingData = await _repositoryContext.FileMapping.Where(x => x.FileDetailId == mapping.FileDetailId).FirstOrDefaultAsync();
                if (existingData == null)
                    await _repositoryContext.FileMapping.AddAsync(mapping);
                else
                {
                    existingData.TargetId = mapping.TargetId;
                    existingData.FileCategoryId = mapping.FileCategoryId;
                    _repositoryContext.FileMapping.Update(mapping);
                }
            }
            return true;
        }

        public async Task<Guid> Create(FileDetail model)
        {
            base.Create(model);
            await _repositoryContext.SaveChangesAsync();
            return model.Id;
        }

        public async Task<bool> Delete(Guid Id)
        {
            var fileMappings = await _repositoryContext.FileMapping.Where(fm => fm.Id == Id).FirstOrDefaultAsync();
            fileMappings.IsDeleted = true;
            _repositoryContext.FileMapping.Update(fileMappings);
            _repositoryContext.SaveChanges();
            return true;
        }

        public async Task<List<FileDetailDto>> GetAll(Guid TargetId, string Origin)
        {
            try
            {
                QueryBuilder _query = new QueryBuilder();
                var _queryParameters = CreateDynamicParameters();
                _query.Columns = new string[]{
                    "mfm.Id,mfd.OriginalName,mfd.ContentType,mfd.FileName,mfm.TargetId,CONCAT(@OriginURL,FileURL) as FileURL "
                };
                _query.Table = "Media.FileMapping mfm ";
                _query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = $"Media.FileDetail mfd ",
                    Criteria = "mfd.Id = mfm.FileDetailId "
                });
                _query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mfm.TargetId = @TargetId"
                });
                _query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mfm.IsDeleted=0"
                });

                _queryParameters.Add("TargetId", TargetId, DbType.Guid);
                _queryParameters.Add("OriginURL", Origin+"/", DbType.String);
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(_query.BuildQuery());
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<FileDetailDto>(sql.ToString(), _queryParameters)).ToList();
                }

            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }
    }
}
