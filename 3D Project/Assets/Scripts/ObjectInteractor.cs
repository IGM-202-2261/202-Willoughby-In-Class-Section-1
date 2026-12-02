using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class ObjectInteractor : MonoBehaviour
{
    [SerializeField] private float interactDistance = 5.0f;
    [SerializeField] private LayerMask interactLayers;
    [SerializeField] private Transform[] warpPositions;

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        if(ctx.performed)
        {
            RaycastHit hit;
            bool hitAnObject = Physics.Raycast(
                transform.position,
                transform.forward,
                out hit,
                interactDistance,
                interactLayers);

            if(hitAnObject)
            {
                Material hitMaterial = hit.collider.gameObject.GetComponent<Renderer>().material;
                hitMaterial.DOColor(Random.ColorHSV(), 2.0f).OnComplete(() =>
                {
                    Vector3 newPos = warpPositions[Random.Range(0, warpPositions.Length - 1)].position;
                    hit.collider.transform.DOMove(newPos, 2.0f);//.SetEase(Ease.InOutExpo);
                    hit.collider.transform.DORotate(new Vector3(90, 180, 0), 2.0f);
                });
            }
        }
    }
}
