//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule property-modifiers
	//

	[DataContract]
	public class	property_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule property-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule property-modifiers
		{
			g_property_modifiers_1 = 1,	// property-modifier

			g_property_modifiers_2 = 2,	// property-modifiers property-modifier

		};
		#endregion
		#region production markers associated with the syntax rule property-modifiers

		// markers associated with production: property-modifiers -> property-modifier

		public enum production_marker_1 : ushort
		{
			m_property_modifier,
			final
		};

		// markers associated with production: property-modifiers -> property-modifiers property-modifier

		public enum production_marker_2 : ushort
		{
			m_property_modifiers,
			m_property_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule property-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule property-modifiers

		//
		// Constructor associated with the following production(s)
		// property-modifiers -> property-modifier

		//

		public property_modifiers (property_modifier p_property_modifier) : base ((uint) ProductionID._property_modifiers_ID, (uint) production_kind.g_property_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_property_modifier = p_property_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// property-modifiers -> property-modifiers property-modifier

		//

		public property_modifiers (property_modifiers p_property_modifiers, property_modifier p_property_modifier) : base ((uint) ProductionID._property_modifiers_ID, (uint) production_kind.g_property_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_property_modifiers = p_property_modifiers;
			children[1] = m_property_modifier = p_property_modifier;
		}

		public property_modifiers () { }

		// Copy constructor

		public property_modifiers (property_modifiers p_property_modifiers) : base (p_property_modifiers.id, p_property_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_property_modifiers.appInfo;
			switch ((production_kind) p_property_modifiers.kind)
			{
				case production_kind.g_property_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_property_modifier = (p_property_modifiers.m_property_modifier != null) ? new property_modifier (p_property_modifiers.m_property_modifier) : null) != null) m_property_modifier.parent = this;
					break;
				case production_kind.g_property_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_property_modifiers = (p_property_modifiers.m_property_modifiers != null) ? new property_modifiers (p_property_modifiers.m_property_modifiers) : null) != null) m_property_modifiers.parent = this;
					if ((children [1] = m_property_modifier = (p_property_modifiers.m_property_modifier != null) ? new property_modifier (p_property_modifiers.m_property_modifier) : null) != null) m_property_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "property_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new property_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_property_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule property-modifiers

		// Content changing function(s) associated with production(s) of syntax rule property-modifiers

		//
		// Content changing function associated with following production(s)
		// property-modifiers -> property-modifier

		//

		public void change(property_modifier p_property_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_property_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_property_modifier = p_property_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// property-modifiers -> property-modifiers property-modifier

		//

		public void change(property_modifiers p_property_modifiers, property_modifier p_property_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_property_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_property_modifiers = p_property_modifiers;
			children [1] = m_property_modifier = p_property_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule property-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_property_modifier != null) && node.m_property_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule property-modifiers

		//
		// emit production tree node associated with any production of syntax rule property-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_property_modifiers_1:
						// emit syntax tree node associated with production
						// property-modifiers: property-modifier

						s += " " + node.m_property_modifier.Emit (depth - 1);
						break;
					case production_kind.g_property_modifiers_2:
						// emit syntax tree node associated with production
						// property-modifiers: property-modifiers property-modifier

						s += " " + node.m_property_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule property-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "property_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_property_modifiers_1:
						// emit syntax tree node associated with production
						// property-modifiers: property-modifier

						str += node.m_property_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_property_modifiers_2:
						// emit syntax tree node associated with production
						// property-modifiers: property-modifiers property-modifier

						str += ' ';
						str += node.m_property_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule property-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule property-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					property_modifiers.production_kind kind = (property_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case property_modifiers.production_kind.g_property_modifiers_1:
							// traverse syntax tree node associated with production
							// property-modifiers: property-modifier

							node.m_property_modifier.Visit (visitor, appData);
							break;
						case property_modifiers.production_kind.g_property_modifiers_2:
							// traverse syntax tree node associated with production
							// property-modifiers: property-modifiers property-modifier

							node.m_property_modifier.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (property_modifiers node = this; node != null; node = node.m_property_modifiers)
			{
				node.parent = parent;
				node.m_property_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule property-modifiers
		//

		public void _init ()
		{
			m_property_modifier = null;
			m_property_modifiers = null;
		}

		public delegate object IteratorDelegate (property_modifiers p_property_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<property_modifiers> stack = new Stack<property_modifiers> ();
			property_modifiers p_property_modifiers;
			for (p_property_modifiers = this; p_property_modifiers != null; p_property_modifiers = p_property_modifiers.m_property_modifiers)
				stack.Push (p_property_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule property-modifiers

		// counter of all nodes associated with syntax rule property-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule property-modifiers
		[DataMember (Name = "m_property_modifier")] public property_modifier m_property_modifier { get; private set; }
		[DataMember (Name = "m_property_modifiers")] public property_modifiers m_property_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule property-modifiers

		// delegate function (callback) prototype associated with syntax rule property-modifiers
		public delegate bool property_modifiers_Callback (SyntaxTreeCallbackReason reason, property_modifiers.production_kind kind, property_modifiers p_property_modifiers);

		// event associated with syntax rule property-modifiers
		public event property_modifiers_Callback property_modifiers_Event;

		// event trigger associated with syntax rule property-modifiers
		public bool Raise_property_modifiers_Event (SyntaxTreeCallbackReason reason, property_modifiers.production_kind kind, property_modifiers p_property_modifiers)
		{
			bool? status = property_modifiers_Event?.Invoke (reason, kind, p_property_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule property-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule property-modifiers
		//

		public void Traverse (property_modifiers p_property_modifiers)
		{
			if (p_property_modifiers.isLocked())
				return;
			if (Raise_property_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (property_modifiers.production_kind) p_property_modifiers.kind, p_property_modifiers))
				p_property_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					property_modifiers.production_kind kind = (property_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_property_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case property_modifiers.production_kind.g_property_modifiers_1:
								// traverse syntax tree node associated with production
								// property-modifiers: property-modifier

								if (Raise_property_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_property_modifier);
								node.turn_inc ();
								Raise_property_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case property_modifiers.production_kind.g_property_modifiers_2:
								// traverse syntax tree node associated with production
								// property-modifiers: property-modifiers property-modifier

								if (Raise_property_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_property_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_property_modifier);
								node.turn_inc ();
								Raise_property_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_property_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_property_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (property_modifiers.production_kind) p_property_modifiers.kind, p_property_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule property-modifiers
		//

		public void TraverseCommon (property_modifiers p_property_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_property_modifiers.kind, p_property_modifiers))
				p_property_modifiers.Iterate (null, (node, appData) =>
				{
					property_modifiers.production_kind kind = (property_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case property_modifiers.production_kind.g_property_modifiers_1:
							// traverse syntax tree node associated with production
							// property-modifiers: property-modifier

							TraverseCommon (node.m_property_modifier);
							break;
						case property_modifiers.production_kind.g_property_modifiers_2:
							// traverse syntax tree node associated with production
							// property-modifiers: property-modifiers property-modifier

							TraverseCommon (node.m_property_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_property_modifiers.kind, p_property_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule property-modifiers

		//
		// create syntax tree node associated with production
		// property-modifiers: property-modifier

		//

		public property_modifiers property_modifiers_1 (property_modifier p_property_modifier)
		{
			property_modifiers p_property_modifiers_ref = new property_modifiers(p_property_modifier);
			p_property_modifier.parent = p_property_modifiers_ref;
			Raise_property_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifiers.production_kind.g_property_modifiers_1, p_property_modifiers_ref);
			return p_property_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifiers: property-modifiers property-modifier

		//

		public property_modifiers property_modifiers_2 (property_modifiers p_property_modifiers, property_modifier p_property_modifier)
		{
			property_modifiers p_property_modifiers_ref = new property_modifiers(p_property_modifiers, p_property_modifier);
			p_property_modifiers.parent = p_property_modifiers_ref;
			p_property_modifier.parent = p_property_modifiers_ref;
			Raise_property_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifiers.production_kind.g_property_modifiers_2, p_property_modifiers_ref);
			return p_property_modifiers_ref;
		}
		#endregion
	};
}
