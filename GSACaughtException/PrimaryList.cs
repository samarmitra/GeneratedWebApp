using System;
using System.Collections;
using System.Configuration;
using System.Collections.Generic;
using System.Text;

namespace GSACaughtException
{
    /// <summary>
    /// Summary description for PrimaryList.
    /// </summary>
    public class PrimaryList : PrimaryItem, IEnumerable
    {
        Hashtable _primaryList;
        public int position;
        public PrimaryList()
        {
            //instantiate the primary list object
            _primaryList = new Hashtable();
            //when performing a foreach loop the indexer is incremented
            //first. So in order to make it a zero-based indexed the position
            //is initialized as -1. Then ++position = 0
            position = -1;
        }

        public IEnumerator GetEnumerator()
        {
            return new PrimaryListEnumerator(this);
        }

        //returns the number of objects in the collection
        public int ListCount
        {
            get { return _primaryList.Count; }
        }

        public object this[string loc]
        {
            get { return (object)_primaryList[loc]; }
        }

        public void Add(object _item, int loc)
        {
            _primaryList.Add(Convert.ToString(loc), _item);
        }
        public void Add(object _item)
        {
            _primaryList.Add(Convert.ToString(ListCount), _item);
        }
        public bool MoveFirst()
        {
            if (ListCount > 0)
            {
                position = 0;
                return true;
            }
            else
            {
                position = -1;
                return false;
            }
        }
        public bool MoveNext()
        {
            if ((++position) >= (ListCount - 1))
            {
                position = -1;
                return false;
            }
            else
                return true;
        }
        public object CurrentItem()
        {
            return (object)_primaryList[position.ToString()];
        }

        public object GetNext()
        {
            return (object)_primaryList[(position + 1).ToString()];
        }
        private class PrimaryListEnumerator : IEnumerator
        {
            PrimaryList eList;
            int location;
            public PrimaryListEnumerator(PrimaryList eList)
            {
                this.eList = eList;
                location = -1;
            }
            //Inorder to allow for iteration using the foreach loop
            //the IEnumerator interface comes
            //with three functions
            //these are MoveNext(), Current() and Reset()

            //the following function increments the indexer position
            //if indexer is not a valid location then it enters false
            //else true
            public bool
                MoveNext()
            {
                ++location;
                return (location > eList.ListCount - 1) ? false : true;
            }

            //returns the currently selected object
            public object Current
            {
                get
                {
                    return eList[(string)Convert.ToString(location)];
                }
            }

            //reset the indexer. first thing called during a foreach loop
            public void Reset()
            {
                location = -1;
            }
        }
    }
}
