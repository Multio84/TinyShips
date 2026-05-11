using UnityEngine;

namespace World.View
{
    public sealed class DecorationSpawnerQuadro : DecorationSpawner
    {
        [SerializeField] private GameObject[] places;     // the third pos should the one, that uses bigOffset on X
        public override GameObject[] Places => places;


        protected override void RandomizePlacesOffset()
        {
            foreach (var place in Places) {
                float xOffset = Random.Range(-smallOffset, smallOffset);
                float zOffset = Random.Range(-smallOffset, smallOffset);

                place.transform.localPosition += new Vector3(xOffset, 0, zOffset);
            }
        }
    }
}
