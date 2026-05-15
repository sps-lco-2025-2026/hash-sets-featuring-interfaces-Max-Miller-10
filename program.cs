Console.WriteLine("Dodgy File-Based app attempt at testing... \n\n\n\n\n\n");

var students = new List<SPSStudent>
            {
                new("Bob Rob",      Year.Year12, "JK"),
                new("Ben Pen",      Year.Year13, "ML"),
                new("Larry Garry",      Year.Year12, "JK"),
                new("Rodney Dodney",       Year.Year13, "SR"),
                new("Roland Noland",   Year.Year12, "ML"),
                new("Finn Binn",     Year.Year13, "JK"),
                new("Ari Harry",     Year.Year12, "SR"),
            };

var chainingSet = new SPS_HashSet<SPSStudent>(5, UsedCollisionStrategy.SeparateChaining);

foreach (var s in students)
{
  chainingSet.Add(s);
  Console.WriteLine($"We aded: {s}");
}

chainingSet.PrintContents();

var duplicate = new SPSStudent("Bob Rob", Year.Year12, "JK");
chainingSet.Add(duplicate);
Console.WriteLine($"  Re-added Bob Rob (should not duplicate)");

Console.WriteLine($"  IsPresent(Alice Zhao): {chainingSet.IsPresent(new SPSStudent("Bob Rob", Year.Year12, "JK"))}");
Console.WriteLine($"  IsPresent(Unknown):    {chainingSet.IsPresent(new SPSStudent("Unknown X", Year.Year12, "XX"))}");


var linearSet = new SPS_HashSet<SPSStudent>(5, UsedCollisionStrategy.LinearProbing);

foreach (var s in students)
{
  linearSet.Add(s);
  Console.WriteLine($"  Added: {s}");
}

linearSet.PrintContents();


Console.WriteLine($"  IsPresent(Finn Binn):  {linearSet.IsPresent(new SPSStudent("Finn Binn", Year.Year13, "SR"))}");
Console.WriteLine($"  IsPresent(Ghost):      {linearSet.IsPresent(new SPSStudent("Ghost", Year.Year12, "XX"))}");

foreach (var s in students)
  Console.WriteLine($"  {s,-45} HashCode: {s.GetHashCode()}");

Console.WriteLine("Done.");

enum Year
{
  Year12,
  Year13
}
enum UsedCollisionStrategy
{
  SeparateChaining,
  LinearProbing
}
class SPSStudent
{
  public readonly string Name;
  public readonly Year Year;
  public readonly string TutorInitials;

  public SPSStudent(string name, Year year, string tutorInitials)
  {
    Name = name;
    Year = year;
    TutorInitials = tutorInitials;
  }

  public override string ToString()
  {
    return $"{Name} | {Year} | Tutor: {TutorInitials}";
  }

  public override bool Equals(object obj)
  {
    if (obj is SPSStudent other)
      return GetHashCode() == other.GetHashCode();
    return false;
  }

  public override int GetHashCode()
  {
    return ToString().GetHashCode();
  }
}



class SPS_HashSet<T>
{
  private List<object> _buckets; //I use objects in a really sketchy way but it kinda works?...
  private int _size;
  private int _count;
  private readonly UsedCollisionStrategy _strategy;
  private const double LoadFactorThreshold = 0.7;

  public SPS_HashSet(int size, UsedCollisionStrategy strategy)
  {
    _size = size;
    _strategy = strategy;
    _count = 0;
    _buckets = [.. new object[_size]];
  }

  private int GetBucketIndex(T item)
  {
    int hash = item.GetHashCode();
    return Math.Abs(hash % _size);
  }

  public void Add(T item)
  {
    if ((double)_count / _size >= LoadFactorThreshold)
      Rebalance();

    if (_strategy == UsedCollisionStrategy.SeparateChaining)
      AddChaining(item);
    else
      AddLinearProbing(item);
  }

  private void AddChaining(T item)
  {
    int index = GetBucketIndex(item);

    if (_buckets[index] == null)
    {
      var chain = new List<T> { item };
      _buckets[index] = chain;
      _count++;
    }
    else
    {
      var chain = (List<T>)_buckets[index];
      if (!chain.Contains(item))
      {
        chain.Add(item);
        _count++;
      }
    }
  }

  private void AddLinearProbing(T item)
  {
    int index = GetBucketIndex(item);
    int probeCount = 0;

    while (_buckets[index] != null && probeCount < _size)
    {
      if (_buckets[index] is T existing && existing.Equals(item))
        return;
      index = (index + 1) % _size;
      probeCount++;
    }

    if (probeCount < _size)
    {
      _buckets[index] = item;
      _count++;
    }
  }

  public bool IsPresent(T item)
  {
    if (_strategy == UsedCollisionStrategy.SeparateChaining)
      return IsPresentChaining(item);
    else
      return IsPresentLinearProbing(item);
  }

  private bool IsPresentChaining(T item)
  {
    int index = GetBucketIndex(item);
    if (_buckets[index] == null) return false;
    var chain = (List<T>)_buckets[index];
    return chain.Contains(item);
  }

  private bool IsPresentLinearProbing(T item)
  {
    int index = GetBucketIndex(item);
    int probeCount = 0;

    while (_buckets[index] != null && probeCount < _size)
    {
      if (_buckets[index] is T existing && existing.Equals(item))
        return true;
      index = (index + 1) % _size;
      probeCount++;
    }
    return false;
  }

  private void Rebalance()
  {
    int newSize = _size * 2;
    var oldBuckets = _buckets;
    int oldSize = _size;

    _size = newSize;
    _count = 0;
    _buckets = [.. new object[_size]];

    Console.WriteLine($"[Rebalancing from {oldSize} to{newSize} buckets]");

    for (int i = 0; i < oldSize; i++)
    {
      if (oldBuckets[i] == null) continue;

      if (_strategy == UsedCollisionStrategy.SeparateChaining)
      {
        var chain = (List<T>)oldBuckets[i];
        foreach (var item in chain)
          AddChaining(item);
      }
      else
      {
        if (oldBuckets[i] is T item)
          AddLinearProbing(item);
      }
    }
  }

  public void PrintContents()
  {
    Console.WriteLine($"\n  HashSet ({_strategy}, size={_size}, count={_count}):");
    for (int i = 0; i < _size; i++)
    {
      if (_buckets[i] == null) continue;

      if (_strategy == UsedCollisionStrategy.SeparateChaining)
      {
        var chain = (List<T>)_buckets[i];
        Console.WriteLine($"    [{i}] -> " + string.Join(" -> ", chain));
      }
      else
      {
        Console.WriteLine($"    [{i}] -> {_buckets[i]}");
      }
    }
  }
}

