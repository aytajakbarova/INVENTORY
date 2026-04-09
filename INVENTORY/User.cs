using System;
using System.Collections.Generic;
using System.Text;


class User
{  public string Username { get; set; }
    public int Age { get; set; }

    public override string ToString() => $"{Username} - {Age}";
}
