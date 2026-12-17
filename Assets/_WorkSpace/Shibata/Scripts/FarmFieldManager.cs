using UnityEngine;
using Random = UnityEngine.Random;

public class FarmFieldManager : MonoBehaviour
{
    [SerializeField]
    private FarmPlot[] _farmPlots;

    public void ResetRandomPlots(int enemCount)
    {
        for (int i = 0; i < enemCount; i++)
        {
            int rand = Random.Range(0,_farmPlots.Length);

            _farmPlots[rand].ResetState();
        }
    }
}
