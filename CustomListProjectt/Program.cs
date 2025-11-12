using CustomListProjectt;

CustomList<int> list = new CustomList<int>();
list.Add(1);
list.Clear();
list.AddRange(10,20,30);
list.Insert(0, 5);
list.InsertRange(2, 15, 25);
list.Remove(20);
list.RemoveAt(0);
for (int i = 0; i < list.Count; i++)
{
        Console.WriteLine(list.arr[i]);
}

