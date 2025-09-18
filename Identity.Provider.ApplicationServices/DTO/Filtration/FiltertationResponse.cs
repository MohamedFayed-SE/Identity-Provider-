using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Filtration
{
    public class FiltertationResponse<T>
    {
        public T Data { get; set; }
        public int TotalRecords { get; set; }
        public FiltertationResponse()
        {
            
        }
        public FiltertationResponse(T data,int totalRecords)
        {
            Data = data;
            TotalRecords = totalRecords;
        }


    }
}
