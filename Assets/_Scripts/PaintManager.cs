using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using Unity.Collections;
using UnityEngine.Rendering;
using System.Runtime.CompilerServices;

public class PaintManager : MonoBehaviour
{
	[SerializeField] private PlayerMovement playerMovement;
	[SerializeField] private Transform playerPos;
	[SerializeField] private Rigidbody2D rb;
    [SerializeField] Texture2D texture;        //Starting image.
	private RenderTexture rt;                //RenderTexture to use as buffer.
	private Texture2D readbackTexture;
	[SerializeField] private List<Texture2D> splatlist = new List<Texture2D>();
	[SerializeField] private Texture2D lastSplat, stampTexture;
	[SerializeField] private MeshRenderer meshRenderer;
	public Material canvasMaterial;
	public Material paintMaterial;
	[SerializeField] private string renderTextureMaterial;
	[Range(0f, 1f)]
	[SerializeField] private float requiredPaintPercentage;
	private int i;
	private float playerSpeed;
	private float paintCount;
	private bool roomCleared;
	private bool hasRun;
	[SerializeField] private Texture2D splatterOne, splatterTwo, splatterThree, splatterFour, splatterFive;
	[SerializeField] PaintTracker paintTracker;
	public UnityEvent abovePaintPercentage;

	void Awake()
	{
		meshRenderer = GetComponent<MeshRenderer>();
		rt = new RenderTexture (1024, 1024, 32);  
		rt.Create();         //Create RenderTexture 512x512 pixels in size.
		meshRenderer.sharedMaterials = new Material[]
		{
			paintMaterial,
		};
		meshRenderer.materials[0].SetTexture(renderTextureMaterial, rt);   //Assign my RenderTexure to be the main texture of my object.
		Graphics.Blit (texture, rt);                     //Blit my starting texture to my RenderTexture.
		
		splatlist.Add(splatterOne);
		splatlist.Add(splatterTwo);
		splatlist.Add(splatterThree);
		splatlist.Add(splatterFour);
		splatlist.Add(splatterFive);
	}

	private Texture2D randomSplatter()
	{
		if (lastSplat != null)
		{
			splatlist.Remove(lastSplat);
		}
		i = Random.Range(0, splatlist.Count);
		if (lastSplat != null)
		{
			splatlist.Add(lastSplat);
		}
		lastSplat = splatlist[i];
		return lastSplat;
	}

    void LateUpdate()
    {
		if (rb.linearVelocity.magnitude > 0.05f || playerMovement.IsGrappleHeld())
		{
			{
				if (playerMovement.IsGrappleHeld())
				{
					playerSpeed = playerMovement.currentSpeed;
					
				}
				else
				{
					playerSpeed = rb.linearVelocity.magnitude;
				}
			}
			CreateSplatter(playerPos, playerSpeed);
    	}
	}

	private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
		{
			paintTracker.resetTotalPainted();
		}
    }

	public float returnPixelCount()
	{
		if (readbackTexture == null || readbackTexture.width != rt.width || readbackTexture.height != rt.height)
        {
            if (readbackTexture != null) Destroy(readbackTexture);
            bool isLinear = QualitySettings.activeColorSpace == ColorSpace.Linear;
            readbackTexture = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false, isLinear);
        }
        RenderTexture.active = rt;
        readbackTexture.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0, false);
        readbackTexture.Apply(false);
        RenderTexture.active = null;

        NativeArray<Color32> pixels = readbackTexture.GetRawTextureData<Color32>();
		float amountOfPixels = (float)pixels.Length * requiredPaintPercentage;
		return amountOfPixels;
	}

	public bool returnRoomCleared()
	{
		return roomCleared;
	}

	public float accessPaintPercentage()
	{
		return requiredPaintPercentage;
	}

	public void CreateSplatter(Transform pos, float stampsize)
	{
		Bounds mapBounds = meshRenderer.bounds;
		
		float quadX = Mathf.InverseLerp(mapBounds.min.x, mapBounds.max.x, pos.position.x);
		float quadY = Mathf.InverseLerp(mapBounds.min.y, mapBounds.max.y, pos.position.y);
		if (quadX <= 0f || quadX >= 1f || quadY <= 0f || quadY >= 1f)
		{
			return;
		}
		float quadPosX = quadX * rt.width;
		float quadPosY = (1f - quadY) * rt.height; 

		stampTexture = randomSplatter();
		
		float quadWidth = (stampTexture.width * stampsize/2) / mapBounds.size.x;
		float quadHeight = (stampTexture.height * stampsize/2) / mapBounds.size.y;
		
		/* if (roomCleared) //evil paint splash mechanic where the whole room gets flooded once you hit a certain percentage, it felt jank tho so its commented out
		{
			quadWidth *= 200;
			quadHeight *= 200;
		}
		*/
		
		float rotationAngle = Random.Range(0f, 360f);


		RenderTexture.active = rt;                      //Set my RenderTexture active so DrawTexture will draw to it.
		GL.PushMatrix ();								//Saves both projection and modelview matrices to the matrix stack.
		GL.LoadPixelMatrix (0, 1024, 1024, 0);			//Setup a matrix for pixel-correct rendering.
		Matrix4x4 rotationMatrix = Matrix4x4.TRS(new Vector3(quadPosX, quadPosY, 0f), Quaternion.Euler(0f, 0f, rotationAngle), Vector3.one);
		GL.MultMatrix(rotationMatrix);
		Graphics.DrawTexture (new Rect (-quadWidth / 2f, -quadHeight / 2f, quadWidth, quadHeight), stampTexture);
		GL.PopMatrix ();								//Restores both projection and modelview matrices off the top of the matrix stack.
		RenderTexture.active = null;                    //De-activate my RenderTexture.
		if (!hasRun)
		{
			paintCount = paintTracker.CountGreenPixels(rt);
			
		}
		if (((paintCount / 100f) >= requiredPaintPercentage) && !roomCleared)
		{
			hasRun = true;
			roomCleared = true;
			paintCount = paintTracker.CountGreenPixels(rt);
			abovePaintPercentage.Invoke();
		}
	}
}
