using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApiCrud.Domain.Entities.Primitives
{
    public abstract class Entity<TKey>
    {
        public TKey Id { get; set; }
    }
}
