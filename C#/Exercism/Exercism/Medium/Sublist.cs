using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercism.Medium
{
    public enum SublistType
    {
        Equal,
        Unequal,
        Superlist,
        Sublist
    }

    public static class Sublist
    {
        public static SublistType Classify<T>(List<T> list1, List<T> list2)
            where T : IComparable
        {
            if (list1.Count == list2.Count)
            {
                if (AreListsEqual<T>(list1, list2))
                    return SublistType.Equal;
            }
            if (list1.Count == 0 && list2.Count != 0) return SublistType.Sublist;
            if (list1.Count != 0 && list2.Count == 0) return SublistType.Superlist;

            if (list1.Count < list2.Count)
            {
                if (IsSublist<T>(list1, list2))
                {
                    return SublistType.Sublist;
                }
            }

            if (list1.Count > list2.Count)
            {
                if (IsSuperlist<T>(list1, list2)) return SublistType.Superlist;
            }

            return SublistType.Unequal;
        }

        private static bool AreListsEqual<T>(List<T> list1, List<T> list2)
        {

            for (int i = 0; i < list1.Count; i++)
                if (!list1[i].Equals(list2[i]))
                    return false;

            return true;
        }

        private static bool IsSublist<T>(List<T> list1, List<T> list2)
        {

            for (int i = 0; i < list1.Count; i++)
            {

                for (int j = 0; j < list2.Count; j++)
                {
                    if (list1[i].Equals(list2[j]))
                    {
                        if (!(list2.Count - j >= list1.Count)) continue;
                        if (AreListsEqual<T>(list1, list2.Slice(j, list1.Count))) return true;
                    }
                }
            }

            return false;

        }


        private static bool IsSuperlist<T>(List<T> list1, List<T> list2)
        {

            for (int i = 0; i < list2.Count; i++)
            {

                for (int j = 0; j < list1.Count; j++)
                {
                    if (list2[i].Equals(list1[j]))
                    {
                        if (!(list1.Count - j >= list2.Count)) continue;
                        if (AreListsEqual<T>(list1.Slice(j, list2.Count), list2)) return true;

                    }
                }
            }

            return false;

        }
    }
}
