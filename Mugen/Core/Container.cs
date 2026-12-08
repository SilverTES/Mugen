

namespace Mugen.Core
{
    public class ZIndex
    {
        public bool _isAlive = true; // Help Garbage Collector management ! if not null then check if _isAlive or not !!!

        public float _z = 0;
        public int _index = -1;
    }
    /// <summary>
    /// Base IContainer [object, object, object, ...] : Add, Delete, 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Container<T> where T : ZIndex
    {
        public List<T?> _objects = new List<T?>();
        public Stack<int> _freeObjects = new Stack<int>();

        public int Count()
        {
            return _objects.Count;
        }
        public int NbActive()
        {
            return _objects.Count - _freeObjects.Count;
        }
        public bool IsEmpty()
        {
            return _objects.Count == 0;
        }
        public void SetAt(int index, T obj)
        {
            if (index >= 0 && index < _objects.Count)
                _objects[index] = obj;
        }
        public T? At(int index)
        {
            if (index >= 0 && index < _objects.Count)
                return _objects[index];
            else
                return null;

        }

        void AddObject(T obj)
        {
            int index = _objects.Count;
            obj._index = index;
            _objects.Add(obj);
        }
        public T? Add(T obj)
        {
            if (null != obj)
            {
                if (_freeObjects.Count > 0)
                {
                    int freeChildIndex = _freeObjects.Pop();
                    //int freeChildIndex = _freeObjects.Peek();

                    obj._index = freeChildIndex;


                    if (null != _objects[freeChildIndex]) // If Garbage Collector haven't kill this one then Add new Element in list !
                    {
                        if (!_objects[freeChildIndex]!._isAlive)
                        {
                            _objects[freeChildIndex] = obj;
                        }
                        else
                        {
                            // Index cannot be reused, add new element
                            AddObject(obj);
                            // Push the index back since it wasn't used
                            _freeObjects.Push(freeChildIndex);
                        }
                    }
                    else
                    {
                        _objects[freeChildIndex] = obj;
                    }

                    //_freeObjects.Pop();
                }
                else
                {
                    AddObject(obj);
                }
            }

            return obj;
        }
        private void Kill(int index)
        {
            if (index < 0 || index >= _objects.Count) return;

            if (null != _objects[index]) _objects[index]!._isAlive = false;
            _objects[index] = null;
            _freeObjects.Push(index);
        }
        public void Delete(int index)
        {
            //Misc.log("Begin delete Object :" + index + " \n");
            if (_objects.Count > 0)
                if (index >= 0 && index < _objects.Count)
                {
                    if (null != _objects[index])
                    {
                        //if (null != _objects[index]) _objects[index]!._isAlive = false;
                        //_objects[index] = null;
                        //_freeObjects.Push(index);
                        Kill(index);

                    }
                }

        }
        public void Delete(T obj)
        {
            if (null != obj)
            {
                int index = obj._index;

                //if (null != _objects[index]) _objects[index]!._isAlive = false;
                //_objects[index] = null;
                //_freeObjects.Push(index); // Add index as free !
                Kill(index);

            }
        }
        //public void Remove(T obj)
        //{
        //    if (null != obj)
        //    {
        //        _objects.Remove(obj);
        //    }
        //}
        public T? First()
        {
            return _objects.First();
        }
        public T? Last()
        {
            return _objects.Last();
        }
        public int FirstId()
        {
            return 0;
        }
        public int LastId()
        {
            return _objects.Count - 1;
        }
        public int FirstActiveId()
        {
            int id = FirstId();
            while (id < _objects.Count && null == _objects[id])
            {
                ++id;
            }
            return id < _objects.Count ? id : -1;
        }
        public int LastActiveId()
        {
            int id = LastId();
            while (id >= 0 && null == _objects[id])
            {
                --id;
            }
            return id >= 0 ? id : -1;
        }

    }
}
