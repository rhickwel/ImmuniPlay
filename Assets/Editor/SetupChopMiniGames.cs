using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// Run from the menu: Tools > Setup Chop MiniGames
/// Sets up MiniGame2 (Broccoli) and MiniGame3 (Carrot) chopping mechanics.
public static class SetupChopMiniGames
{
    [MenuItem("Tools/Setup Chop MiniGames")]
    public static void Run()
    {
        // Find MiniGame objects in scene
        var all = Resources.FindObjectsOfTypeAll<GameObject>();
        GameObject mg2 = Find(all, "MiniGame2");
        GameObject mg3 = Find(all, "MiniGame3");
        GameObject mg4 = Find(all, "MiniGame4");
        GameObject mg5 = Find(all, "MiniGame5");

        if (mg2 == null) { Debug.LogError("MiniGame2 not found"); return; }
        if (mg3 == null) { Debug.LogError("MiniGame3 not found"); return; }
        if (mg4 == null) { Debug.LogError("MiniGame4 not found"); return; }
        if (mg5 == null) { Debug.LogError("MiniGame5 not found"); return; }

        SetupMiniGame2(mg2, mg3);
        SetupMiniGame3(mg3, mg4);
        SetupMiniGame4(mg4, mg5);
        SetupMiniGame5(mg5);

        // Mark scene dirty and save
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SetupChopMiniGames] Done. Scene saved.");
    }

    // ─────────────────────────── MiniGame2 ───────────────────────────
    static void SetupMiniGame2(GameObject mg2, GameObject mg3)
    {
        var chops  = mg2.transform.Find("Chops");
        var broccoli = mg2.transform.Find("Broccoli");

        // Remove all TapeMeasureDrag
        RemoveAll<TapeMeasureDrag>(mg2);

        // Setup each Chop
        var chopNames = new[] { "Chop1", "Chop2" };
        foreach (var chopName in chopNames)
            SetupChop(chops.Find(chopName));

        // Wire chain: Chop1.onAllCut -> Chop2.SetActive(true)  (re-fetch after SetupChop recreated them)
        var cc1 = chops.Find("Chop1").Find("Interact").GetComponent<ChopController>();
        WireOnAllCutSetActive(cc1, chops.Find("Chop2").gameObject, true);

        // Ensure WholeBreccoli exists
        EnsureWholeVeggie(broccoli, "WholeBroccoli",
            "Assets/Assets/Global Assets/Props/Foods/Broccoli.png",
            new Vector2(600f, 573f));

        // Hide pieces
        var brocPieces = new[] { "TopRight", "TopLeft", "BottomRight", "BottomLeft" };
        foreach (var p in brocPieces) SetActive(broccoli, p, false);

        // ChopSeparateEffect on Broccoli
        var effect2 = EnsureEffect(broccoli.gameObject, broccoli.Find("WholeBroccoli").gameObject);
        var assembled2 = new Dictionary<string, Vector2>
        {
            {"TopRight",    new Vector2( 140.5f,   78f)},
            {"TopLeft",     new Vector2(-155f,      78f)},
            {"BottomRight", new Vector2(  39.2f, -208.5f)},
            {"BottomLeft",  new Vector2( -52.3f, -208f)},
        };
        var spread2 = new Dictionary<string, Vector2>
        {
            {"TopRight",    new Vector2( 210f,  130f)},
            {"TopLeft",     new Vector2(-230f,  130f)},
            {"BottomRight", new Vector2( 100f, -290f)},
            {"BottomLeft",  new Vector2(-130f, -290f)},
        };
        SetEffectPieces(effect2, broccoli, assembled2, spread2);

        // Wire Chop2.onAllCut -> Broccoli.Separate()
        var cc2 = chops.Find("Chop2").Find("Interact").GetComponent<ChopController>();
        WireOnAllCutSeparate(cc2, effect2);

        // Wire effect2.onSeparateComplete -> MG3 on, MG2 off
        WireCompleteSetActive(effect2, mg3, true);
        WireCompleteSetActive(effect2, mg2, false);

        EditorUtility.SetDirty(mg2);
        Debug.Log("[SetupChopMiniGames] MiniGame2 (Broccoli) configured.");
    }

    // ─────────────────────────── MiniGame3 ───────────────────────────
    static void SetupMiniGame3(GameObject mg3, GameObject mg4)
    {
        var chops = mg3.transform.Find("Chops");
        var parts = mg3.transform.Find("CarrotParts");

        // Remove all TapeMeasureDrag
        RemoveAll<TapeMeasureDrag>(mg3);

        // Setup each Chop
        var chopNames = new[] { "Chop1", "Chop2", "Chop3", "Chop4" };
        foreach (var chopName in chopNames)
            SetupChop(chops.Find(chopName));

        // Wire chain: Chop1->2->3->4
        var pairs = new[] { ("Chop1","Chop2"), ("Chop2","Chop3"), ("Chop3","Chop4") };
        foreach (var (from, to) in pairs)
        {
            var cc = chops.Find(from).Find("Interact").GetComponent<ChopController>();
            WireOnAllCutSetActive(cc, chops.Find(to).gameObject, true);
        }

        // WholeCarrot
        EnsureWholeVeggie(parts, "WholeCarrot",
            "Assets/Assets/Global Assets/Props/Foods/Carrots.png",
            new Vector2(400f, 700f));

        // Hide all 7 pieces
        var carrotPieces = new[] { "Top","TopRight","MiddleRight","BottomRight","TopLeft","MiddleLeft","BottomLeft" };
        foreach (var p in carrotPieces) SetActive(parts, p, false);

        // ChopSeparateEffect on CarrotParts
        var effect3 = EnsureEffect(parts.gameObject, parts.Find("WholeCarrot").gameObject);
        var assembled3 = new Dictionary<string, Vector2>
        {
            {"Top",          new Vector2( 226f,  246f)},
            {"TopRight",     new Vector2( 214f,  140f)},
            {"MiddleRight",  new Vector2( 107f,   24f)},
            {"BottomRight",  new Vector2( -42f,  -96f)},
            {"TopLeft",      new Vector2( 130f,  213f)},
            {"MiddleLeft",   new Vector2(  29f,   92f)},
            {"BottomLeft",   new Vector2( -70f,  -69f)},
        };
        var spread3 = new Dictionary<string, Vector2>
        {
            {"Top",          new Vector2( 226f,  380f)},
            {"TopRight",     new Vector2( 380f,  220f)},
            {"MiddleRight",  new Vector2( 320f,   24f)},
            {"BottomRight",  new Vector2( 200f, -200f)},
            {"TopLeft",      new Vector2( -60f,  360f)},
            {"MiddleLeft",   new Vector2(-160f,   92f)},
            {"BottomLeft",   new Vector2(-220f, -200f)},
        };
        SetEffectPieces(effect3, parts, assembled3, spread3);

        // Wire Chop4.onAllCut -> CarrotParts.Separate()
        var cc4 = chops.Find("Chop4").Find("Interact").GetComponent<ChopController>();
        WireOnAllCutSeparate(cc4, effect3);

        // Wire effect3.onSeparateComplete -> MG4 on, MG3 off
        WireCompleteSetActive(effect3, mg4, true);
        WireCompleteSetActive(effect3, mg3, false);

        EditorUtility.SetDirty(mg3);
        Debug.Log("[SetupChopMiniGames] MiniGame3 (Carrot) configured.");
    }

    // ─────────────────────────── MiniGame4 ───────────────────────────
    static void SetupMiniGame4(GameObject mg4, GameObject mg5)
    {
        var chops = mg4.transform.Find("Chops");
        var parts = mg4.transform.Find("PotatoParts");

        // Remove all TapeMeasureDrag
        RemoveAll<TapeMeasureDrag>(mg4);

        // Setup each Chop (Chop1 horizontal, Chop2 vertical)
        var chopNames = new[] { "Chop1", "Chop2" };
        foreach (var chopName in chopNames)
            SetupChop(chops.Find(chopName));

        // Wire chain: Chop1.onAllCut -> Chop2.SetActive(true)
        var cc1 = chops.Find("Chop1").Find("Interact").GetComponent<ChopController>();
        WireOnAllCutSetActive(cc1, chops.Find("Chop2").gameObject, true);

        // WholePotatoe
        EnsureWholeVeggie(parts, "WholePotato",
            "Assets/Assets/Global Assets/Props/Foods/Potato.png",
            new Vector2(500f, 450f));

        // Hide all 4 pieces
        var potatoPieces = new[] { "TopRight", "BottomRight", "TopLeft", "BottomLeft" };
        foreach (var p in potatoPieces) SetActive(parts, p, false);

        // ChopSeparateEffect on PotatoParts
        var effect4 = EnsureEffect(parts.gameObject, parts.Find("WholePotato").gameObject);
        var assembled4 = new Dictionary<string, Vector2>
        {
            { "TopRight",    new Vector2( 139.25f,  109.5f) },
            { "BottomRight", new Vector2( 137.25f,    4.0f) },
            { "TopLeft",     new Vector2( -86.75f,   92.5f) },
            { "BottomLeft",  new Vector2(-146.75f, -108.0f) },
        };
        var spread4 = new Dictionary<string, Vector2>
        {
            { "TopRight",    new Vector2( 260f,  200f) },
            { "BottomRight", new Vector2( 260f, -120f) },
            { "TopLeft",     new Vector2(-220f,  200f) },
            { "BottomLeft",  new Vector2(-280f, -200f) },
        };
        SetEffectPieces(effect4, parts, assembled4, spread4);

        // Wire Chop2.onAllCut -> PotatoParts.Separate()
        var cc2 = chops.Find("Chop2").Find("Interact").GetComponent<ChopController>();
        WireOnAllCutSeparate(cc2, effect4);

        // Wire effect4.onSeparateComplete -> MG5 on, MG4 off
        WireCompleteSetActive(effect4, mg5, true);
        WireCompleteSetActive(effect4, mg4, false);

        EditorUtility.SetDirty(mg4);
        Debug.Log("[SetupChopMiniGames] MiniGame4 (Potato) configured.");
    }

    // ─────────────────────────── MiniGame5 ───────────────────────────
    static void SetupMiniGame5(GameObject mg5)
    {
        var vegetables = mg5.transform.Find("Vegetables");
        var stove      = mg5.transform.Find("Stove");
        var target     = stove.Find("Target").GetComponent<RectTransform>();
        var dc         = mg5.GetComponent<DropCounter>();

        // Stove veggies: remove CanvasGroup (was used for alpha preview),
        // set inactive so DragToTargetFixed can show them via SetActive
        var stoveVegNames = new[] { "Carrot", "Broccoli", "Potato" };
        foreach (var name in stoveVegNames)
        {
            var stoveVeg = stove.Find(name).gameObject;
            // Remove CanvasGroup (no longer needed — SetActive controls visibility)
            var cg = stoveVeg.GetComponent<CanvasGroup>();
            if (cg != null) Object.DestroyImmediate(cg);
            stoveVeg.SetActive(false);   // hidden until dropped
        }

        // Wire each board veggie: add DragToTargetFixed, set target, show/hide, onDropped->DropCounter.Add
        foreach (var vegName in stoveVegNames)
        {
            var boardVeg  = vegetables.Find(vegName).gameObject;
            var stoveVeg  = stove.Find(vegName).gameObject;

            // Remove old DragToTargetFixed if any
            var old = boardVeg.GetComponent<DragToTargetFixed>();
            if (old != null) Object.DestroyImmediate(old);

            // Add Image for raycasting if missing
            if (boardVeg.GetComponent<Image>() == null)
            {
                var img = boardVeg.AddComponent<Image>();
                img.color = new Color(1, 1, 1, 0);
                img.raycastTarget = true;
            }

            var dtf = boardVeg.AddComponent<DragToTargetFixed>();
            var so  = new SerializedObject(dtf);

            so.FindProperty("targetArea").objectReferenceValue          = target;
            so.FindProperty("snapToTarget").boolValue                   = true;
            so.FindProperty("snapDuration").floatValue                  = 0.4f;
            so.FindProperty("targetProximity").floatValue               = 80f;
            so.FindProperty("snapBackOnMiss").boolValue                 = true;
            // transitionType = DisableAndEnable (0): hides board veggie, shows stove veggie
            so.FindProperty("transitionType").enumValueIndex            = 0;

            // gameObjectsToShow = stove version
            var toShow = so.FindProperty("gameObjectsToShow");
            toShow.arraySize = 1;
            toShow.GetArrayElementAtIndex(0).objectReferenceValue = stoveVeg;

            // gameObjectsToHide = empty (DisableAndEnable already disables the dragged GO)
            so.FindProperty("gameObjectsToHide").arraySize = 0;

            so.ApplyModifiedProperties();

            // Wire onDropped -> DropCounter.Add() via UnityEventTools
            WireDroppedToCounter(dtf, dc);

            EditorUtility.SetDirty(boardVeg);
        }

        // Wire DropCounter.onComplete -> next scene or next minigame
        // (leave empty for now — wire to whatever comes after MiniGame5)
        EditorUtility.SetDirty(mg5);
        Debug.Log("[SetupChopMiniGames] MiniGame5 (Stove) configured.");
    }

    /// Wire DragToTargetFixed.onDropped -> DropCounter.Add()
    static void WireDroppedToCounter(DragToTargetFixed dtf, DropCounter dc)
    {
        UnityAction action = dc.Add;
        var so    = new SerializedObject(dtf);
        var calls = so.FindProperty("onDropped").FindPropertyRelative("m_PersistentCalls.m_Calls");
        calls.arraySize = 0;
        so.ApplyModifiedProperties();
        UnityEventTools.AddVoidPersistentListener(dtf.onDropped, action);
        EditorUtility.SetDirty(dtf);
    }



    /// Fix one Chop: match Interact to Indicator, fix Container, add Image+ChopController.
    static void SetupChop(Transform chop)
    {
        var ind    = chop.Find("Indicator").GetComponent<RectTransform>();
        var indS   = chop.Find("Indicator").Find("Start").GetComponent<RectTransform>();
        var indE   = chop.Find("Indicator").Find("End").GetComponent<RectTransform>();
        var intGO  = chop.Find("Interact").gameObject;
        var intRt  = intGO.GetComponent<RectTransform>();
        var cont   = intGO.transform.Find("Container").GetComponent<RectTransform>();
        var contS  = cont.transform.Find("Start").GetComponent<RectTransform>();
        var contE  = cont.transform.Find("End").GetComponent<RectTransform>();
        var contL  = cont.transform.Find("Line").GetComponent<RectTransform>();

        // Interact = Indicator rect
        intRt.anchorMin        = ind.anchorMin;
        intRt.anchorMax        = ind.anchorMax;
        intRt.pivot            = ind.pivot;
        intRt.anchoredPosition = ind.anchoredPosition;
        intRt.sizeDelta        = ind.sizeDelta;

        // Container stretches to fill Interact
        cont.anchorMin        = Vector2.zero;
        cont.anchorMax        = Vector2.one;
        cont.pivot            = new Vector2(0.5f, 0.5f);
        cont.anchoredPosition = Vector2.zero;
        cont.sizeDelta        = Vector2.zero;

        // ContStart/End match IndStart/End
        contS.anchorMin = contS.anchorMax = new Vector2(0.5f, 0.5f);
        contS.anchoredPosition = indS.anchoredPosition;
        contE.anchorMin = contE.anchorMax = new Vector2(0.5f, 0.5f);
        contE.anchoredPosition = indE.anchoredPosition;

        // Line: pivot (0, 0.5), start width=0
        contL.anchorMin = contL.anchorMax = new Vector2(0.5f, 0.5f);
        contL.pivot            = new Vector2(0f, 0.5f);
        contL.anchoredPosition = indS.anchoredPosition;
        contL.sizeDelta        = new Vector2(0f, 12f);

        // Transparent Image for raycasting
        var img = intGO.GetComponent<Image>() ?? intGO.AddComponent<Image>();
        img.color         = new Color(1, 1, 1, 0);
        img.raycastTarget = true;

        // ChopController
        var old = intGO.GetComponent<ChopController>();
        if (old != null) Object.DestroyImmediate(old);
        var cc = intGO.AddComponent<ChopController>();

        var so    = new SerializedObject(cc);
        var steps = so.FindProperty("steps");
        steps.arraySize = 1;
        var step  = steps.GetArrayElementAtIndex(0);
        step.FindPropertyRelative("guide").objectReferenceValue    = chop.Find("Indicator").gameObject;
        step.FindPropertyRelative("start").objectReferenceValue    = contS;
        step.FindPropertyRelative("end").objectReferenceValue      = contE;
        step.FindPropertyRelative("fillLine").objectReferenceValue = contL;
        step.FindPropertyRelative("reveal").arraySize = 0;
        step.FindPropertyRelative("hide").arraySize   = 0;
        so.FindProperty("grabRadius").floatValue  = 100f;
        so.FindProperty("completeAt").floatValue  = 0.95f;
        so.FindProperty("allowReverse").boolValue = true;
        so.ApplyModifiedProperties();

        EditorUtility.SetDirty(intGO);
    }

    /// Adds or reuses a ChopSeparateEffect on the group GameObject.
    static ChopSeparateEffect EnsureEffect(GameObject group, GameObject wholeVeggie)
    {
        var e = group.GetComponent<ChopSeparateEffect>();
        if (e != null) Object.DestroyImmediate(e);
        e = group.AddComponent<ChopSeparateEffect>();
        e.wholeVeggie = wholeVeggie;
        e.duration    = 0.45f;
        e.startDelay  = 0.05f;
        // Clear persistent listeners on the fresh event (component was just re-added so it's already empty)
        return e;
    }

    static void SetEffectPieces(ChopSeparateEffect effect, Transform parent,
        Dictionary<string, Vector2> assembled, Dictionary<string, Vector2> spread)
    {
        var list = new List<ChopSeparateEffect.Piece>();
        foreach (var kv in assembled)
        {
            var t = parent.Find(kv.Key);
            if (t == null) { Debug.LogWarning("Piece not found: " + kv.Key); continue; }
            list.Add(new ChopSeparateEffect.Piece
            {
                rect        = t.GetComponent<RectTransform>(),
                assembledPos = kv.Value,
                spreadPos    = spread[kv.Key],
            });
        }
        effect.pieces = list.ToArray();
        EditorUtility.SetDirty(effect);
    }

    /// Wire a void UnityEvent -> target.SetActive(value) via SerializedObject on owning MonoBehaviour
    static void WireSetActive(UnityEvent evt, GameObject target, bool value)
    {
        if (evt == null) { Debug.LogError("WireSetActive: evt is null"); return; }
        UnityAction<bool> action = target.SetActive;
        UnityEventTools.AddBoolPersistentListener(evt, action, value);
    }

    /// Wire effect.onSeparateComplete -> target.SetActive(value) via SerializedObject
    static void WireCompleteSetActive(ChopSeparateEffect effect, GameObject target, bool value)
    {
        var so    = new SerializedObject(effect);
        var calls = so.FindProperty("onSeparateComplete").FindPropertyRelative("m_PersistentCalls.m_Calls");
        int idx   = calls.arraySize++;
        var c     = calls.GetArrayElementAtIndex(idx);
        c.FindPropertyRelative("m_Target").objectReferenceValue               = target;
        c.FindPropertyRelative("m_TargetAssemblyTypeName").stringValue        = typeof(GameObject).AssemblyQualifiedName;
        c.FindPropertyRelative("m_MethodName").stringValue                    = "SetActive";
        c.FindPropertyRelative("m_Mode").intValue                             = 6; // Bool
        c.FindPropertyRelative("m_CallState").intValue                        = 2; // RuntimeOnly
        c.FindPropertyRelative("m_Arguments").FindPropertyRelative("m_BoolArgument").boolValue = value;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(effect);
    }

    /// Wire a void UnityEvent -> ChopSeparateEffect.Separate()
    static void WireSeparate(UnityEvent evt, ChopSeparateEffect effect)
    {
        if (evt == null) { Debug.LogError("WireSeparate: evt is null"); return; }
        UnityAction action = effect.Separate;
        UnityEventTools.AddVoidPersistentListener(evt, action);
    }

    /// Wire onAllCut via SerializedObject (bypasses uninitialized UnityEvent field issue)
    static void WireOnAllCutSetActive(ChopController cc, GameObject target, bool value)
    {
        var so    = new SerializedObject(cc);
        var calls = so.FindProperty("onAllCut").FindPropertyRelative("m_PersistentCalls.m_Calls");
        int idx   = calls.arraySize++;
        var c     = calls.GetArrayElementAtIndex(idx);
        c.FindPropertyRelative("m_Target").objectReferenceValue               = target;
        c.FindPropertyRelative("m_TargetAssemblyTypeName").stringValue        = typeof(GameObject).AssemblyQualifiedName;
        c.FindPropertyRelative("m_MethodName").stringValue                    = "SetActive";
        c.FindPropertyRelative("m_Mode").intValue                             = 6; // Bool
        c.FindPropertyRelative("m_CallState").intValue                        = 2; // RuntimeOnly
        c.FindPropertyRelative("m_Arguments").FindPropertyRelative("m_BoolArgument").boolValue = value;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(cc);
    }

    /// Wire onAllCut -> ChopSeparateEffect.Separate() via SerializedObject + UnityEventTools
    static void WireOnAllCutSeparate(ChopController cc, ChopSeparateEffect effect)
    {
        // Clear first via SerializedObject
        var so    = new SerializedObject(cc);
        var calls = so.FindProperty("onAllCut").FindPropertyRelative("m_PersistentCalls.m_Calls");
        calls.arraySize = 0;
        so.ApplyModifiedProperties();
        // Then bind via UnityEventTools for correct type resolution
        UnityAction action = effect.Separate;
        UnityEventTools.AddVoidPersistentListener(cc.onAllCut, action);
        EditorUtility.SetDirty(cc);
    }

    static void EnsureWholeVeggie(Transform parent, string name, string spritePath, Vector2 size)
    {
        var existing = parent.Find(name);
        if (existing != null) Object.DestroyImmediate(existing.gameObject);

        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.SetAsFirstSibling();
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot             = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition  = Vector2.zero;
        rt.sizeDelta         = size;
        var img = go.AddComponent<Image>();
        img.sprite          = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        img.raycastTarget   = false;
        img.preserveAspect  = true;
    }

    static void SetActive(Transform parent, string childName, bool active)
    {
        var t = parent.Find(childName);
        if (t != null) t.gameObject.SetActive(active);
    }

    static void RemoveAll<T>(GameObject root) where T : Component
    {
        foreach (var c in root.GetComponentsInChildren<T>(true))
            Object.DestroyImmediate(c);
    }

    static GameObject Find(GameObject[] all, string name)
    {
        foreach (var g in all) if (g.name == name) return g;
        return null;
    }
}
