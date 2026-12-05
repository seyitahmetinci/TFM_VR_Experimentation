using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace TFM.Puzzle.Tests.PlayMode
{
    // The Puzzle scripts are in the project's default assembly, which a test assembly cannot reference.
    // So the tests talk to them by name: find a component by its class name, then call its method or read its field.
    // If a script is renamed or a member changes, a test fails with a clear message here.
    public static class PuzzleSceneProbe
    {
        private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        public static List<Component> FindAll(string className)
        {
            var found = new List<Component>();
            foreach (var component in UnityEngine.Object.FindObjectsByType<Component>(FindObjectsInactive.Include))
            {
                if (component.GetType().Name == className)
                    found.Add(component);
            }

            return found;
        }

        // The check button that is on in this variant (the scene has one for each variant, only one is active)
        public static Component ActiveCheckButton()
        {
            foreach (var button in FindAll("CheckHatsOnTouch"))
            {
                if (((Behaviour)button).isActiveAndEnabled)
                    return button;
            }

            throw new InvalidOperationException("No active CheckHatsOnTouch in the scene");
        }

        // The stand of each hat, by the hat's name
        public static Dictionary<string, Component> StandsByHatName()
        {
            var stands = new Dictionary<string, Component>();
            foreach (var stand in FindAll("HatStandTrigger"))
            {
                if (!stand.gameObject.activeInHierarchy) continue;
                stands[Get<string>(stand, "correctHatName")] = stand;
            }

            return stands;
        }

        public static Dictionary<string, GameObject> HatsByName()
        {
            var hats = new Dictionary<string, GameObject>();
            foreach (var hat in Get<GameObject[]>(ActiveCheckButton(), "hats"))
            {
                if (hat != null) hats[hat.name] = hat;
            }

            return hats;
        }

        // The Desktop grabbers share a base class, so a member may be declared there: look up the chain of base classes
        public static T Get<T>(object target, string memberName)
        {
            for (var type = target.GetType(); type != null; type = type.BaseType)
            {
                var field = type.GetField(memberName, Any | BindingFlags.DeclaredOnly);
                if (field != null) return (T)field.GetValue(target);

                var property = type.GetProperty(memberName, Any | BindingFlags.DeclaredOnly);
                if (property != null) return (T)property.GetValue(target);
            }

            throw new MissingMemberException(target.GetType().Name, memberName);
        }

        public static object Call(object target, string methodName, params object[] arguments)
        {
            for (var type = target.GetType(); type != null; type = type.BaseType)
            {
                var method = type.GetMethod(methodName, Any | BindingFlags.DeclaredOnly);
                if (method != null) return method.Invoke(target, arguments);
            }

            throw new MissingMethodException(target.GetType().Name, methodName);
        }

        // The Desktop grabber of the short variant, as installed in the scene when the Desktop rig is spawned
        public static Component ActiveComponent(string className)
        {
            foreach (var component in FindAll(className))
            {
                if (((Behaviour)component).isActiveAndEnabled)
                    return component;
            }

            throw new System.InvalidOperationException("No active " + className + " in the scene");
        }
    }
}
