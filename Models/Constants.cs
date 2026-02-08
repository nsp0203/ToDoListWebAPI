using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Constants
    {
        public enum ItemPriorityLevel
        {
           
            Low = 1,
            Medium = 2,
            High = 3,
        }

        public enum ItemCategory 
        {
            Work = 0,
            Personal = 1
        }
    }
}