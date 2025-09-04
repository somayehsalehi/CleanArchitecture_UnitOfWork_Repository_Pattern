
namespace Domain.Entities
{
    public class Role : IBaseEntity,IIsDelete
    {
        #region Properties
        public string Title { get; set; }
        DateTimeOffset IBaseEntity.CreatedDate { get; set; }
        string IBaseEntity.CreatedBy { get; set; }
        DateTimeOffset IBaseEntity.LastModifiedDate { get; set; }
        string IBaseEntity.LastModifiedBy { get; set; }
        bool IIsDelete.IsDelete { get; set; }
        #endregion
    }
}
