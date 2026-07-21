using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySQLDB.Entities
{
    [Table("SocialExperimentEmail")]
    public class SocialExperimentEmail : CrudEntity
    {
        [Required]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }
    }
}
