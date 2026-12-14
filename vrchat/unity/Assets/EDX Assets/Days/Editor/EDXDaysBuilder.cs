// EDX Days for VRChat: editor builder, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//   EDX Assets > Days > Create Days Board        (also GameObject > EDX Assets > Days Board)
//   EDX Assets > Days > Add Seasonal Switch      (adds EDX Seasonal to the selected object)
// Built with E_DX Udon Core's UI kit; saved as "EDX Days Board.prefab" next to the script.
#if UNITY_EDITOR
using System;
using UdonSharpEditor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using VRC.Udon;
using RBI.Core;

namespace RBI.Days
{
    public static class EDXDaysBuilder
    {
        private const string LayoutVersion = "1";
        private const float W = 1200f, H = 760f;
        private const int Rows = 6;

        private static string PrefabPath()
        {
            return EDXUIKit.FolderOf(typeof(EDXDaysBoard), "Assets/EDX Assets/Days") + "/EDX Days Board.prefab";
        }

        [MenuItem("EDX Assets/Days/Create Days Board", false, 0)]
        [MenuItem("GameObject/EDX Assets/Days Board", false, 11)]
        public static void Create()
        {
            EDXUIKit.CreateTool("the Days Board", new Type[] { typeof(EDXDaysBoard) }, PrefabPath(), LayoutVersion, Build, true);
        }

        [MenuItem("EDX Assets/Days/Rebuild Prefab", false, 1)]
        public static void Rebuild()
        {
            EDXUIKit.WhenReady("the Days Board", new Type[] { typeof(EDXDaysBoard) }, () => EDXUIKit.BuildPrefab(PrefabPath(), Build));
        }

        [MenuItem("EDX Assets/Days/Add Seasonal Switch", false, 2)]
        public static void AddSeasonal()
        {
            GameObject target = Selection.activeGameObject;
            if (target == null)
            {
                EditorUtility.DisplayDialog("EDX Assets: Days", "Select the GameObject that should hold the switch (an empty one is fine), then try again.", "OK");
                return;
            }
            EDXUIKit.WhenReady("EDX Seasonal", new Type[] { typeof(EDXSeasonal) }, () =>
            {
                var seasonal = target.AddUdonSharpComponent<EDXSeasonal>();
                Undo.RegisterCreatedObjectUndo(UdonSharpEditorUtility.GetBackingUdonBehaviour(seasonal), "Add EDX Seasonal");
                Selection.activeGameObject = target;
                Debug.Log("[EDX Assets] Added EDX Seasonal to " + target.name + ". List what to switch and set the dates in the Inspector.");
            });
        }

        [MenuItem("EDX Assets/Days/Open days.etworks.xyz", false, 20)]
        public static void Site()
        {
            Application.OpenURL("https://days.etworks.xyz/");
        }

        private static GameObject Build(UnityEngine.SceneManagement.Scene scene)
        {
            GameObject root = EDXUIKit.Canvas(scene, "EDX Days Board", W, H, 0.0015f);
            EDXUIKit.MarkLayout(root, LayoutVersion);
            Material card = EDXUIKit.PanelMaterial("Card", 0.1f, 0.006f);
            EDXUIKit.Img(root, "Background", 0, 0, W, H, EDXUIKit.Night, true, EDXUIKit.PanelMaterial("Board", 0.05f, 0.004f, 0.5f));
            EDXUIKit.Txt(root, "Title", 48, 34, 600, 52, "EDX DAYS", 38, EDXUIKit.Rose, TextAnchor.MiddleLeft, FontStyle.Bold);

            var board = root.AddUdonSharpComponent<EDXDaysBoard>();
            UdonBehaviour ub = UdonSharpEditorUtility.GetBackingUdonBehaviour(board);
            if (ub == null || ub.programSource == null)
            {
                Debug.LogError("[EDX Assets] The Days Board's Udon program wasn't assigned. Let UdonSharp finish compiling, then try again.");
                UnityEngine.Object.DestroyImmediate(root);
                return null;
            }

            // The year ring: a Rose UI track, the native radial fill on top, a disc in the middle
            Sprite circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            var left = EDXUIKit.Img(root, "Year", 40, 110, 440, 610, EDXUIKit.Panel, false, card).gameObject;
            EDXUIKit.Img(left, "Track", 40, 40, 360, 360, EDXUIKit.Raised, false, EDXUIKit.RingMaterial("Days Track", 0.16f, 0f));
            var fill = EDXUIKit.Img(left, "Fill", 40, 40, 360, 360, EDXUIKit.Rose, false);
            fill.sprite = circle;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Radial360;
            fill.fillOrigin = (int)Image.Origin360.Top;
            fill.fillClockwise = true;
            fill.fillAmount = 0.95f;
            var hole = EDXUIKit.Img(left, "Middle", 69, 69, 302, 302, EDXUIKit.Panel, false);
            hole.sprite = circle;
            board.yearRing = fill;
            board.percentText = EDXUIKit.Txt(left, "Percent", 70, 160, 300, 90, "", 72, EDXUIKit.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            board.yearText = EDXUIKit.Txt(left, "Year", 70, 248, 300, 40, "", 26, EDXUIKit.Dim, TextAnchor.MiddleCenter);
            board.dayText = EDXUIKit.Txt(left, "Day", 24, 440, 392, 44, "", 28, EDXUIKit.Ink, TextAnchor.MiddleCenter);
            board.leftText = EDXUIKit.Txt(left, "Left", 24, 490, 392, 44, "", 28, EDXUIKit.Rose, TextAnchor.MiddleCenter);
            EDXUIKit.Txt(left, "Note", 24, 548, 392, 36, "By your own clock and calendar", 20, EDXUIKit.Dim, TextAnchor.MiddleCenter);

            // Today and the countdowns
            var right = EDXUIKit.Img(root, "Countdowns", 500, 110, 660, 610, EDXUIKit.Panel, false, card).gameObject;
            board.dateText = EDXUIKit.Txt(right, "Today", 32, 24, 596, 56, "", 38, EDXUIKit.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            EDXUIKit.Txt(right, "Heading", 32, 88, 596, 34, "Coming up", 24, EDXUIKit.Dim, TextAnchor.MiddleLeft);
            board.rows = new GameObject[Rows];
            board.rowNames = new Text[Rows];
            board.rowDates = new Text[Rows];
            board.rowCounts = new Text[Rows];
            Material rowMat = EDXUIKit.PanelMaterial("Row", 0.3f);
            for (int r = 0; r < Rows; r++)
            {
                var row = EDXUIKit.Img(right, "Countdown " + (r + 1), 24, 132 + r * 76, 612, 66, EDXUIKit.Raised, false, rowMat).gameObject;
                board.rows[r] = row;
                board.rowNames[r] = EDXUIKit.Txt(row, "Name", 22, 0, 260, 66, "", 28, EDXUIKit.Ink, TextAnchor.MiddleLeft);
                board.rowDates[r] = EDXUIKit.Txt(row, "Date", 286, 0, 150, 66, "", 24, EDXUIKit.Dim, TextAnchor.MiddleLeft);
                board.rowCounts[r] = EDXUIKit.Txt(row, "Days", 440, 0, 150, 66, "", 30, EDXUIKit.Ink, TextAnchor.MiddleRight, FontStyle.Bold);
            }
            EditorUtility.SetDirty(board);
            return root;
        }
    }
}
#endif
