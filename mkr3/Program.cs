using System;
using System.Collections;
using System.Collections.Generic;


class GeoNode
{
    public string Name { get; set; }
    public List<GeoNode> Children { get; set; }

    public GeoNode(string name)
    {
        Name = name;
        Children = new List<GeoNode>();
    }

    public void AddChild(GeoNode child)
    {
        Children.Add(child);
    }
}


class BreadthFirstIterator : IEnumerator<GeoNode>
{
    private Queue<GeoNode> queue;
    private GeoNode current;

    public BreadthFirstIterator(GeoNode root)
    {
        queue = new Queue<GeoNode>();
        if (root != null)
            queue.Enqueue(root);
    }

    public GeoNode Current => current;

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        if (queue.Count == 0)
            return false;

        current = queue.Dequeue();

        foreach (var child in current.Children)
        {
            queue.Enqueue(child);
        }

        return true;
    }

    public void Reset()
    {
        throw new NotImplementedException();
    }

    public void Dispose() { }
}

class Program
{
    static void Main()
    {
       
        GeoNode country = new GeoNode("Україна");

       
        GeoNode lvivRegion = new GeoNode("Львiвська область");
        GeoNode kyivRegion = new GeoNode("Київська область");

        
        GeoNode yavorivDistrict = new GeoNode("Яворiвський район");
        GeoNode lvivDistrict = new GeoNode("Львiвський район");
        GeoNode boryspilDistrict = new GeoNode("Бориспiльський район");

        
        GeoNode novoyavorivsk = new GeoNode("Новояворiвськ");
        GeoNode lviv = new GeoNode("Львiв");
        GeoNode boryspil = new GeoNode("Бориспiль");

       
        GeoNode shevchenko = new GeoNode("вул. Шевченка");
        GeoNode franko = new GeoNode("вул. Франка");
        GeoNode centralna = new GeoNode("вул. Центральна");

        
        country.AddChild(lvivRegion);
        country.AddChild(kyivRegion);

        lvivRegion.AddChild(yavorivDistrict);
        lvivRegion.AddChild(lvivDistrict);
        kyivRegion.AddChild(boryspilDistrict);

        yavorivDistrict.AddChild(novoyavorivsk);
        lvivDistrict.AddChild(lviv);
        boryspilDistrict.AddChild(boryspil);

        novoyavorivsk.AddChild(shevchenko);
        lviv.AddChild(franko);
        boryspil.AddChild(centralna);

        
        var iterator = new BreadthFirstIterator(country);

        Console.WriteLine("Обхід в ширину:");
        while (iterator.MoveNext())
        {
            Console.WriteLine(iterator.Current.Name);
        }
    }
}