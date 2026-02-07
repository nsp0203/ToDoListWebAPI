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
           
            Low = 0,
            Medium = 1,
            High = 2,
        }

        public enum ItemCategory 
        {
            Work = 0,
            Personal = 1
        }
    }
}