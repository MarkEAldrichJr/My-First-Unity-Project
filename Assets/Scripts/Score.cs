using TMPro;
using UnityEngine;
public class Score : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private TextMeshProUGUI scoreText;
    private int distanceToEnd;
    
	private void Update ()
	{
		distanceToEnd = (int) Mathf.Round(player.position.x - 82 + 10000);
        scoreText.SetCharArray(ConvertIntToChar(distanceToEnd));
	}
	private static char[] ConvertIntToChar(int n)
	{
		//shamelessly stolen from a tutorial
		// Count digits in number N
		var m = n;
		var digit = 0;
     
		while (m > 0)
		{
         
			// Increment number of digits
			digit++;
 
			// Truncate the last
			// digit from the number
			m /= 10;
		}
 
		// Declare char array for result

		var arr1 = new char[digit + 1];
 
		var arr = new char[digit];
 
		// Separating integer into digits and
		// accomodate it to character array
		var index = 0;
     
		while (n > 0)
		{
			arr1[++index] = (char)(n % 10 + '0');
 
			n /= 10;
		}
 
		// Reverse the array for result
		int i;
		for(i = 0; i < index; i++)
		{
			arr[i] = arr1[index - i];
		}
 
		// Return char array
		return (char[])arr;
	}
}