using UnityEngine;

namespace World.View
{
    public sealed class DecorationSpawnerTriple : DecorationSpawner
    {
        [SerializeField] private GameObject[] places;     // the third pos should the one, that uses bigOffset on X
        public override GameObject[] Places => places;


        protected override void RandomizePlacesOffset()
        {
            for (int i = 0; i < Places.Length; i++)
            {
                float xOffset = i < 2 ? Random.Range(-smallOffset, smallOffset) : Random.Range(-bigOffset, bigOffset);
                float zOffset = Random.Range(-smallOffset, smallOffset);
                Places[i].transform.localPosition += new Vector3(xOffset, 0, zOffset);
            }
        }
    }
}
