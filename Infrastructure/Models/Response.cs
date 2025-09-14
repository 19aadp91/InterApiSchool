using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Models
{
    public class Response<T> where T : class
    {
        public T? Body { get; set; }
        public IEnumerable<Error>? Errors { get; set; }
    }
}
