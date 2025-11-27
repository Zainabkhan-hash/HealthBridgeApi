using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTO
{
	public class ResultDTO
	{
        public bool status { get; set; }
        public object? result { get; set; }
        public string message { get; set; }
        public IList? Errors { get; set; }
    }
}
