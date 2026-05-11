using UnityEngine;

namespace World.View
{
    public sealed class DecorationSpawnerSingle : DecorationSpawner
    {
        [SerializeField] private GameObject[] places;     // the third pos should the one, that uses bigOffset on X
        public override GameObject[] Places => places;

        protected override void RandomizePlacesOffset()
        {
            float xOffset = Random.Range(-bigOffset, bigOffset);
            float zOffset = Random.Range(-bigOffset, bigOffset);

            Places[0].transform.localPosition += new Vector3(xOffset, 0, zOffset);
        }
    }
}
