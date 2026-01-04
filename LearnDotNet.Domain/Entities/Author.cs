using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnDotNet.Domain.Entities
{
    public class Author : BaseEntity
    {
        public string Name { get; set; }
        public string DOB { get; set; }
    }
}
