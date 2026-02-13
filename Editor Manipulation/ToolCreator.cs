

namespace Util
{
    using UnityEngine;
    using _Collectable;
    using CunSystem;
    using HealthSystem;
    using _Collectable.Item;
    using Inventory.Manager;
    using PushableObject;


    #if UNITY_EDITOR
    using UnityEditor;
    using Unity.VisualScripting;
    using Extension;
#endif



    [ExecuteInEditMode()]
    public class ToolCreator 
    {

        [MenuItem("GameObject/LeukPrefab/Create/Collector")]
        public static void CreatCollectable()
        {
            var obj = Load(Path._collectable);
            var selected = Selection.activeGameObject;
            if (obj)
            {
                obj.transform.parent = selected.transform;
                obj.transform.ResetTransform();
            }

        }


        [MenuItem("GameObject/LeukPrefab/Create/CunZone")]
        public static void CreatCunZone()
        {
            var obj = Load(Path._cunZone);
            var selected = Selection.activeGameObject;
            if (obj)
            {
                obj.transform.parent = selected.transform;
                obj.transform.ResetTransform();
            }
        }
       


        [MenuItem("GameObject/LeukPrefab/Create/DamageZone")]
        public static void CreatEnnemy()
        {
            var obj = Load(Path._ennemy);
            var selected = Selection.activeGameObject;
            if (obj)
            {
                obj.transform.parent = selected.transform;
                obj.transform.ResetTransform();
            }
        }

        [MenuItem("GameObject/LeukPrefab/Create/AnimationTrigger")]
        public static void CreateAnimationTrigger()
        {
            var obj = Load(Path._createAnimationTrigger);
            var selected = Selection.activeGameObject;
            if (obj)
            {
                obj.transform.parent = selected.transform;
                obj.transform.ResetTransform();
            }

        }
        [MenuItem("GameObject/LeukPrefab/Create/NPC")]
        public static void CreateNPC()
        {
            var obj = Load(Path._NPC);
            var selected = Selection.activeGameObject;
            if (obj)
            {
                obj.transform.parent = selected.transform;
                obj.transform.ResetTransform();
            }
        }

        [MenuItem("GameObject/LeukPrefab/Create/CameraPathBased")]
        public static void CreateCameraPathBased()
        {
            var obj = Load(Path._camera);
            var selected = Selection.activeGameObject;
            if (obj)
            {
                obj.transform.parent = selected.transform;
                obj.transform.ResetTransform();
            }
        }

        [MenuItem("GameObject/LeukPrefab/Create/Tree")]
        public static void CreateTree()
        {
            var obj = Load(Path._tree);
            var selected = Selection.activeGameObject;
            if (obj)
            {
                obj.transform.parent = selected.transform;
                obj.transform.ResetTransform();
            }

        }

        [MenuItem("GameObject/LeukPrefab/Create/HintGiver")]
        public static void CreateHintGiver()
        {
            var obj = Load(Path._hintGiver);
            var selected = Selection.activeGameObject;
            if (obj)
            {
                obj.transform.parent = selected.transform;
                obj.transform.ResetTransform();
            }

        }


        // Add


        [MenuItem("GameObject/LeukPrefab/Add/Collectable")]
        public static void AddCollectable()
        {
            if (!AnIsObjSelected() ) return;
            if (Alreadyhave(Selection.activeGameObject)) return;


            Debug.Log(Alreadyhave(Selection.activeGameObject));
            var objs = Selection.objects;
            if (objs.Length > 1)
            {
                foreach (GameObject obj in objs)
                {
                    var comp = obj.AddComponent<Collectable>();
                    if (comp == null)
                        obj.AddComponent<Collectable>();
                }
                return;
            }

            Selection.activeGameObject.AddComponent<Collectable>();
        }


        [MenuItem("GameObject/LeukPrefab/Add/CunZone")]
        public static void AddCunZone()
        {
            if (!AnIsObjSelected()) return;
            if (Alreadyhave(Selection.activeGameObject)) return;



            var objs = Selection.objects;
            if (objs.Length > 1)
            {
                foreach (GameObject obj in objs)
                {
                    var comp = obj.AddComponent<CunChecker>();
                    if (comp == null)
                        obj.AddComponent<CunChecker>();
                }
                return;
            }
            Selection.activeGameObject.AddComponent<CunChecker>();
        }


        [MenuItem("GameObject/LeukPrefab/Add/DamageZone")]
        public static void AddEnnemy()
        {
            if (!AnIsObjSelected()) return;
            if (Alreadyhave(Selection.activeGameObject)) return;


            var objs = Selection.objects;
            if (objs.Length > 1)
            {
                foreach (GameObject obj in objs)
                {
                    var comp = obj.AddComponent<Ennemy>();
                    if (comp == null)
                        obj.AddComponent<Ennemy>();
                }
                return;
            }
            Selection.activeGameObject.AddComponent<Ennemy>();
        }


        [Tooltip("Can Only creat when player inventory is selected")]
        [MenuItem("GameObject/LeukPrefab/Add/InventorySlot")]
        public static void AddInventoryInitSlot()
        {
            if (!AnIsObjSelected()) return;
            var obj = Selection.activeGameObject;
            var comp = obj.GetComponent<PlayerInventory>();
            if (comp != null)
            {
                var objLoaded = Load(Path._inventorySlot);
                objLoaded.transform.SetParent(obj.transform, false);
            }
        }

        [MenuItem("GameObject/LeukPrefab/AddMeshColliders")]
        private static void AddMeshToSellectedObjects()
        {
            var gameObjects = Selection.gameObjects;
            var progresse = 0f;
            foreach (var obj in gameObjects)
            {
                EditorUtility.DisplayProgressBar(
                    "Add Mesh To Sellection",
                    "Adding mesh To : " + obj.name,
                    progresse++ / gameObjects.Length
                    );


                //System.Threading.Thread.Sleep(1);
                var haveMesh = obj.transform.TryGetComponent(out MeshRenderer meshR);
                if (haveMesh)
                {
                    var dontHaveMeshCollider = !obj.transform.TryGetComponent(out MeshCollider meschCol);

                    if (dontHaveMeshCollider)
                        obj.AddComponent<MeshCollider>();
                }
                else if (haveMesh == false)
                {
                    var child_Obj = obj.transform.GetChild(0);
                    if (child_Obj == null) return;
                    var childHaveMesh = child_Obj.TryGetComponent(out MeshRenderer childMeshR);

                    if (childHaveMesh)
                    {
                        var dontHaveMeshCollider = !child_Obj.transform.TryGetComponent(out MeshCollider meschCol);

                        if (dontHaveMeshCollider)
                            child_Obj.AddComponent<MeshCollider>();
                    }
                }

            }

            EditorUtility.ClearProgressBar();
        }
       

        [MenuItem("GameObject/LeukPrefab/Add/Pushable")]
        public static void AddPushable()
        {
            if(!AnIsObjSelected()) return;
            var obj = Selection.activeGameObject;
            var isPushable = obj.TryGetComponent<Pushable>(out var puchable);
            if (isPushable == false)
            {
                obj.AddComponent<Pushable>();
                obj.tag = "Pushable";
                var rb = obj.GetComponent<Rigidbody>();
                rb.linearDamping = 1.0f;
                rb.angularDamping = 30;
                rb.mass = 5.0f;
            }
        }

        [MenuItem("GameObject/AligneToLeuk")]
        public static void AligneTransform()
        {
            if (!AnIsObjSelected()) return;
            var obj0 = Selection.gameObjects[0];
            var obj1 = Selection.gameObjects[1];
            obj1.transform.localPosition = obj0.transform.localPosition;
        }
        // TransformTo 

        // Wannned to transform an existen type to a nother by just delating he's component

        /*  [MenuItem("GameObject/LeukPrefab/Transform To/InVentoryInitSlot")]
          public static void InventoryInitSlot()
          {
              if (!AnIsObjSelected()) return;
              if (Alreadyhave(Selection.activeGameObject))
              {

                  var obj = Selection.activeGameObject;

                  var comp = obj.GetComponent<KernelItem>();

                  if (comp != null)
                  {

                  }
              }
          }

          private static T Comp<T>(GameObject obj) where T : class
          {
              if (Alreadyhave(obj))
              {

              }
              return obj.GetComponent<KernelItem>() != null || obj.GetComponent<Ennemy>() != null ||
                  obj.GetComponent<Collectable>() != null || obj.GetComponent<CunChecker>() != null;
          }*/

        private static GameObject Load(string path)
        {
            var obj = PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(path));
            var  _obj = obj as GameObject;
            //_obj.transform.position = Selection.activeGameObject.transform.position;
             return obj as GameObject;
        }

        private static bool AnIsObjSelected()
        {
            return Selection.activeObject != null;
        }
        private static bool Alreadyhave(GameObject obj)
        {
            return obj.GetComponent<ColectableItemStorage>() != null || obj.GetComponent<Ennemy>() != null || 
                obj.GetComponent<Collectable>() != null || obj.GetComponent<CunChecker>() != null;
        }


                                                 // Window Part
        public class LeukGameElements : EditorWindow
        {
            public GameObject objectToCreat;
            public Vector2 scrollPos;
            public Vector2 scrollPoss;

            [MenuItem("LeukCartoon/LeukGameElements")]
            public static void OpenWindow()
            {
                GetWindow<LeukGameElements>();
            }
            
            private void OnGUI()
            {
                objectToCreat = Selection.activeGameObject;
                GUILayout.Label("CREATE or ADD");
                objectToCreat = (GameObject)EditorGUILayout.ObjectField(
                    "Selected GameObject",
                    objectToCreat,
                    typeof(GameObject),
                    true
                    );



                GUILayout.Label("                                          CREATE ");



                scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

                if (GUILayout.Button("DamageZone"))
                {
                    CreatEnnemy();
                }
                if (GUILayout.Button("CunZon"))
                {
                    CreatCunZone();
                }
                if (GUILayout.Button("Collectable"))
                {
                    CreatCollectable();
                }
                if (GUILayout.Button("Tree"))
                {
                    CreateTree();
                }
                if (GUILayout.Button("HintGiver"))
                {
                    CreateHintGiver();
                }
                if (GUILayout.Button("CameraPathBased"))
                {
                    CreateCameraPathBased();
                }

                EditorGUILayout.EndScrollView();



                GUILayout.Label("                                          ADD");



                scrollPoss = EditorGUILayout.BeginScrollView(scrollPoss);

                if (GUILayout.Button("DamageZone"))
                    AddEnnemy();

                if (GUILayout.Button("InventoryInitSlot"))
                    AddInventoryInitSlot();

                if (GUILayout.Button("CunZon"))
                    AddCunZone();

                if (GUILayout.Button("Collectable"))
                    AddCollectable();

                if (GUILayout.Button("Pushable"))
                    AddPushable();

                if (GUILayout.Button("AnimationTrigger"))
                    CreateAnimationTrigger();

                EditorGUILayout.EndScrollView();
            }
        }


        public class LeukMesh : EditorWindow
        {
            //public MonoBehaviour componentToAdd;
            //public int sellectedItem;
            //private static string[] options = new[] { MeshCollider.ToString() };



            [MenuItem("LeukCartoon/Meshs")]
            public static void OpenMeshWindow()
            {
                GetWindow<LeukMesh>();
            }

            private void OnGUI()
            {

                if (GUILayout.Button("Add MeshCollider"))
                    AddMeshToSellectedObjects();

               /* sellectedItem = EditorGUILayout.Popup("Component", sellectedItem, options);

                if (GUILayout.Button("SellectItme"))
                {
                    componentToAdd = options[sellectedItem];
                }*/

            }


          /*  private static void AddComponentToSellectedObjects()
            {
                var gameObjects = Selection.gameObjects;
                var progresse = 0f;
                foreach (var obj in gameObjects)
                {
                    EditorUtility.DisplayProgressBar(
                        "Add Mesh To Sellection",
                        "Adding mesh To : " + obj.name,
                        progresse++ / gameObjects.Length
                        );


                    //System.Threading.Thread.Sleep(1);
                    var haveMesh = obj.transform.TryGetComponent(out MeshRenderer meshR);
                    if (haveMesh)
                    {
                        var dontHaveMeshCollider = !obj.transform.TryGetComponent<MonoBehaviour>(componentToAdd);

                        if (dontHaveMeshCollider)
                            obj.AddComponent<MeshCollider>();
                    }
                    else if (haveMesh == false)
                    {
                        var child_Obj = obj.transform.GetChild(0);
                        if (child_Obj == null) return;
                        var childHaveMesh = child_Obj.TryGetComponent(out MeshRenderer childMeshR);

                        if (childHaveMesh)
                        {
                            var dontHaveMeshCollider = !child_Obj.transform.TryGetComponent(out MeshCollider meschCol);

                            if (dontHaveMeshCollider)
                                child_Obj.AddComponent<MeshCollider>();
                        }
                    }

                }

                EditorUtility.ClearProgressBar();
            }*/

        }
    }
    public static class Path
    {
        public static string _collectable = "Prefabs/Collectable";
        public static string _cunZone = "Prefabs/CunZone";
        public static string _ennemy = "Prefabs/DamageZone";
        public static string _inventorySlot = "Prefabs/InventorySlot";
        public static string _creat_Path = "GameObject/LeukPrefab/Creat/";
        public static string _add_Path = "GameObject/LeukPrefab/Add";
        public static string _createAnimationTrigger = "Prefabs/Trigger/AnimationTrigger";
        public static string _tree = "Prefabs/Tree";
        public static string _hintGiver = "Prefabs/HintGiver";
        public static string _camera = "Prefabs/Camera/CameraType/cameraFocuseZonePath";
        public static string _NPC = "Prefabs/NPC/NPC";
    } 
}
