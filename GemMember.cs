using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Gem
{
    internal class GemMember
    {
        public int id;
        public string name;
        public int age;
        public Gender gender;
        public int MembershipPrice;
        public MembershipType membershipType;
        public int Showprice(MembershipType m)
        {
            if (m == MembershipType.Standard)
                return 500;

            else if (m == MembershipType.Premium)
                return 700;

            return 0;
        }



    }
}
