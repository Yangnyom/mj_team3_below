using UnityEngine;
public class battery : MonoBehaviour {
    Vector3 origin; bool collected;
    void Start() {
        origin = transform.position;
        var tex = Resources.Load<Texture2D>("Rescue/Battery");
        if (tex != null) { tex.filterMode = FilterMode.Point; GetComponent<SpriteRenderer>().sprite = Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),new Vector2(.5f,.5f),tex.height); transform.localScale = Vector3.one; }
        var box = GetComponent<BoxCollider2D>(); if (box != null) box.size = new Vector2(.8f,1f);
    }
    void Update() { transform.position = origin + Vector3.up * (Mathf.Sin(Time.time*3f)*.15f); }
    void OnTriggerEnter2D(Collider2D other) {
        if (collected || other.GetComponentInParent<PlayerMovement_drone>() == null) return;
        collected = true; GameManager.hasBattery = true;
        other.GetComponentInParent<PlayerMovement_drone>().ShowUpgradeMessage(); Destroy(gameObject);
    }
}
