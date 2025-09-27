using UnityEngine;

namespace World.View
{
    public sealed class DecorationSpawnerDouble : DecorationSpawner
    {
        [SerializeField] private GameObject[] places;     // the third pos should the one, that uses bigOffset on X
        public override GameObject[] Places => places;

        protected override void RandomizePlacesOffset()
        {
            foreach (var t in Places) {
                float xOffset = Random.Range(-bigOffset, bigOffset);
                float zOffset = Random.Range(-smallOffset, smallOffset);

                t.transform.localPosition += new Vector3(xOffset, 0, zOffset);
            }
        }

    }
}
