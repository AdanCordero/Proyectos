using System;

namespace Shared
{
    public interface IExParse
    {
        Exception Parse(Exception e);
        bool IsParseable(Exception e);

    }
 }

