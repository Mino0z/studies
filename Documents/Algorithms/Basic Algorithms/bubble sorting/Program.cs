using System;
using System.Collections.Generic;
class Program{
    public static void Main(){
        int[] arr = {1, 3, 2, 4, 2, 1, 5, 1, 3};
        
        bubbleSort(arr);
        
    }
    public static void bubbleSort(int[] arr){
        for(int i = 0; i< arr.Length - 1 ; i++){
            for (int j = 0; j < arr.Length - i -1; j++){
                if(arr[j] > arr[j+1]){
                    int temp = arr[j];
                    arr[j] = arr[j+1];
                    arr[j+1] = temp;
                }
            }
        }
        foreach (int num in arr)
        {
            Console.Write(num + " ");
        }
    }
}