using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User : IBaseEntity, IIsDelete
    {

        #region Properies
        public string Name { get; set; }
        public string Family { get; set; }
        public string NationalCode { get; set; }
        public bool IsDelete { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTimeOffset LastModifiedDate { get; set; }
        public string LastModifiedBy { get; set; }
        #endregion
    }
}
