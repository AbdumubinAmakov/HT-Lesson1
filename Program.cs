//Task1
// int n=Convert.ToInt32(Console.ReadLine());
// if (n < 100)
// {
//     Console.WriteLine(n+((5*n)/100));
// }
// if (n >= 100 && n<=200)
// {
//     Console.WriteLine(n+((7*n)/100));
// }
// else
// {
//     Console.WriteLine(n+((10*n)/100));
// }

//Task2
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// int zarb = 1;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n - 1; i++)
// {
//     if (arr[i] < 0)
//     {
//         Console.Write($"({arr[i]})*");
//     }
//     else
//     {
//         Console.Write($"{arr[i]}*");
//     }
// }
// for (int i = 0; i < n; i++)
// {
//     zarb *= arr[i];
// }
// Console.WriteLine($"{n} = {zarb}");

//Task3
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// int max=int.MinValue;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {
//     if (max < arr[i])
//     {
//         max=arr[i];
//     }
// }
// System.Console.WriteLine(max);

//Task4
// var array = new int[10]{1,1,2,3,4,4,4,5,6,7};
// for(int i=0; i<array.Length; i++)
// {
//     int cnt=0;
//     for(int j=0; j<array.Length; j++)
//     {
//         if(array[i]==array[j]) cnt++;
//     }
//     if (cnt == 1)
//     {
//         System.Console.WriteLine(array[i]);
//     }
// }

//Task5
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// int min=int.MaxValue;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n ; i++)
// {
//     if (min> arr[i])
//     {
//         min=arr[i];
//     }
// }
// System.Console.WriteLine(min);


// Task6
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// int cnt=0;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 1; i < n-1 ; i++)
// {
//     if(arr[i-1]<arr[i] && arr[i+1]<arr[i])
//     {
//         cnt++;
//     }
// }
// System.Console.WriteLine(cnt);

//Task7
//  int n = Convert.ToInt32(Console.ReadLine());
//  int[] arr = new int[n];
//  int p=0;
//  int l=0;
//  for (int i = 0; i < n; i++)
//  {
//      arr[i] = Convert.ToInt32(Console.ReadLine());
//  }
 
//  for (int i = 1; i<n; i++)
//  {
//      if(arr[i]>0 && arr[i-1]>0 || arr[i]<0 && arr[i-1]<0)
//      {
//         p=arr[i-1];
//         l=arr[i];
//      }
//  }
//  System.Console.WriteLine($"{p} {l}");

//Task8
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {
//     if(arr[i]%2!=0)
//     {
//         Console.Write($"{i} ");
//     }
// }

//Task9
int n = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
int a = Convert.ToInt32(Console.ReadLine());
int b = Convert.ToInt32(Console.ReadLine());
for (int i = a; i < b; i++)
{
    if(arr[i]%2!=0)
    {
        Console.Write($"{arr[i]} ");
    }
}


//Task10
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {
//     if(arr[i]%2!=0)
//     {
//         Console.Write($"{arr[i]*arr[i]} ");
//     }
// }