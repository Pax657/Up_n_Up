using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Components.Interfaces;

public interface IObjectPool<T>
{
    T Get(int id);
    void Release(T obj);
}

