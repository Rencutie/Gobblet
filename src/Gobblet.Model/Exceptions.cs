using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Gobblet.Model
{
   
    public class MauvaiseCouleurException : Exception
    {
        public MauvaiseCouleurException()
        {
        }
        public MauvaiseCouleurException(string message)
            : base(message)
        {
        }
        public MauvaiseCouleurException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

       
    }
    public class GobeletTropPetitException : Exception
    {
        public GobeletTropPetitException()
        {
        }
        public GobeletTropPetitException(string message)
            : base(message)
        {
        }
        public GobeletTropPetitException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class PileVideException : Exception
    {
        public PileVideException()
        {
        }
        public PileVideException(string message)
            : base(message)
        {
        }
        public PileVideException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class CoupInvalideException : Exception
    {
        public CoupInvalideException()
        {
        }
        public CoupInvalideException(string message)
            : base(message)
        {
        }
        public CoupInvalideException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class PartieGagneeException : Exception
    {
        public PartieGagneeException()
        {
        }
        public PartieGagneeException(string message)
            : base(message)
        {
        }
        public PartieGagneeException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
