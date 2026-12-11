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
	// class associated with syntax rule interface-modifiers
	//

	[DataContract]
	public class	interface_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-modifiers
		{
			g_interface_modifiers_1 = 1,	// interface-modifier

			g_interface_modifiers_2 = 2,	// interface-modifiers interface-modifier

		};
		#endregion
		#region production markers associated with the syntax rule interface-modifiers

		// markers associated with production: interface-modifiers -> interface-modifier

		public enum production_marker_1 : ushort
		{
			m_interface_modifier,
			final
		};

		// markers associated with production: interface-modifiers -> interface-modifiers interface-modifier

		public enum production_marker_2 : ushort
		{
			m_interface_modifiers,
			m_interface_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule interface-modifiers

		//
		// Constructor associated with the following production(s)
		// interface-modifiers -> interface-modifier

		//

		public interface_modifiers (interface_modifier p_interface_modifier) : base ((uint) ProductionID._interface_modifiers_ID, (uint) production_kind.g_interface_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_modifier = p_interface_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// interface-modifiers -> interface-modifiers interface-modifier

		//

		public interface_modifiers (interface_modifiers p_interface_modifiers, interface_modifier p_interface_modifier) : base ((uint) ProductionID._interface_modifiers_ID, (uint) production_kind.g_interface_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_interface_modifiers = p_interface_modifiers;
			children[1] = m_interface_modifier = p_interface_modifier;
		}

		public interface_modifiers () { }

		// Copy constructor

		public interface_modifiers (interface_modifiers p_interface_modifiers) : base (p_interface_modifiers.id, p_interface_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_modifiers.appInfo;
			switch ((production_kind) p_interface_modifiers.kind)
			{
				case production_kind.g_interface_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_modifier = (p_interface_modifiers.m_interface_modifier != null) ? new interface_modifier (p_interface_modifiers.m_interface_modifier) : null) != null) m_interface_modifier.parent = this;
					break;
				case production_kind.g_interface_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_interface_modifiers = (p_interface_modifiers.m_interface_modifiers != null) ? new interface_modifiers (p_interface_modifiers.m_interface_modifiers) : null) != null) m_interface_modifiers.parent = this;
					if ((children [1] = m_interface_modifier = (p_interface_modifiers.m_interface_modifier != null) ? new interface_modifier (p_interface_modifiers.m_interface_modifier) : null) != null) m_interface_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_interface_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-modifiers

		// Content changing function(s) associated with production(s) of syntax rule interface-modifiers

		//
		// Content changing function associated with following production(s)
		// interface-modifiers -> interface-modifier

		//

		public void change(interface_modifier p_interface_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_modifier = p_interface_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interface-modifiers -> interface-modifiers interface-modifier

		//

		public void change(interface_modifiers p_interface_modifiers, interface_modifier p_interface_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_interface_modifiers = p_interface_modifiers;
			children [1] = m_interface_modifier = p_interface_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_interface_modifier != null) && node.m_interface_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-modifiers

		//
		// emit production tree node associated with any production of syntax rule interface-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_interface_modifiers_1:
						// emit syntax tree node associated with production
						// interface-modifiers: interface-modifier

						s += " " + node.m_interface_modifier.Emit (depth - 1);
						break;
					case production_kind.g_interface_modifiers_2:
						// emit syntax tree node associated with production
						// interface-modifiers: interface-modifiers interface-modifier

						s += " " + node.m_interface_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "interface_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_interface_modifiers_1:
						// emit syntax tree node associated with production
						// interface-modifiers: interface-modifier

						str += node.m_interface_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_interface_modifiers_2:
						// emit syntax tree node associated with production
						// interface-modifiers: interface-modifiers interface-modifier

						str += ' ';
						str += node.m_interface_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					interface_modifiers.production_kind kind = (interface_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case interface_modifiers.production_kind.g_interface_modifiers_1:
							// traverse syntax tree node associated with production
							// interface-modifiers: interface-modifier

							node.m_interface_modifier.Visit (visitor, appData);
							break;
						case interface_modifiers.production_kind.g_interface_modifiers_2:
							// traverse syntax tree node associated with production
							// interface-modifiers: interface-modifiers interface-modifier

							node.m_interface_modifier.Visit (visitor, appData);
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
			for (interface_modifiers node = this; node != null; node = node.m_interface_modifiers)
			{
				node.parent = parent;
				node.m_interface_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule interface-modifiers
		//

		public void _init ()
		{
			m_interface_modifier = null;
			m_interface_modifiers = null;
		}

		public delegate object IteratorDelegate (interface_modifiers p_interface_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<interface_modifiers> stack = new Stack<interface_modifiers> ();
			interface_modifiers p_interface_modifiers;
			for (p_interface_modifiers = this; p_interface_modifiers != null; p_interface_modifiers = p_interface_modifiers.m_interface_modifiers)
				stack.Push (p_interface_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-modifiers

		// counter of all nodes associated with syntax rule interface-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-modifiers
		[DataMember (Name = "m_interface_modifier")] public interface_modifier m_interface_modifier { get; private set; }
		[DataMember (Name = "m_interface_modifiers")] public interface_modifiers m_interface_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-modifiers

		// delegate function (callback) prototype associated with syntax rule interface-modifiers
		public delegate bool interface_modifiers_Callback (SyntaxTreeCallbackReason reason, interface_modifiers.production_kind kind, interface_modifiers p_interface_modifiers);

		// event associated with syntax rule interface-modifiers
		public event interface_modifiers_Callback interface_modifiers_Event;

		// event trigger associated with syntax rule interface-modifiers
		public bool Raise_interface_modifiers_Event (SyntaxTreeCallbackReason reason, interface_modifiers.production_kind kind, interface_modifiers p_interface_modifiers)
		{
			bool? status = interface_modifiers_Event?.Invoke (reason, kind, p_interface_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule interface-modifiers
		//

		public void Traverse (interface_modifiers p_interface_modifiers)
		{
			if (p_interface_modifiers.isLocked())
				return;
			if (Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (interface_modifiers.production_kind) p_interface_modifiers.kind, p_interface_modifiers))
				p_interface_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					interface_modifiers.production_kind kind = (interface_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case interface_modifiers.production_kind.g_interface_modifiers_1:
								// traverse syntax tree node associated with production
								// interface-modifiers: interface-modifier

								if (Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_interface_modifier);
								node.turn_inc ();
								Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case interface_modifiers.production_kind.g_interface_modifiers_2:
								// traverse syntax tree node associated with production
								// interface-modifiers: interface-modifiers interface-modifier

								if (Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_interface_modifier);
								node.turn_inc ();
								Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (interface_modifiers.production_kind) p_interface_modifiers.kind, p_interface_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-modifiers
		//

		public void TraverseCommon (interface_modifiers p_interface_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_interface_modifiers.kind, p_interface_modifiers))
				p_interface_modifiers.Iterate (null, (node, appData) =>
				{
					interface_modifiers.production_kind kind = (interface_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case interface_modifiers.production_kind.g_interface_modifiers_1:
							// traverse syntax tree node associated with production
							// interface-modifiers: interface-modifier

							TraverseCommon (node.m_interface_modifier);
							break;
						case interface_modifiers.production_kind.g_interface_modifiers_2:
							// traverse syntax tree node associated with production
							// interface-modifiers: interface-modifiers interface-modifier

							TraverseCommon (node.m_interface_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_interface_modifiers.kind, p_interface_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-modifiers

		//
		// create syntax tree node associated with production
		// interface-modifiers: interface-modifier

		//

		public interface_modifiers interface_modifiers_1 (interface_modifier p_interface_modifier)
		{
			interface_modifiers p_interface_modifiers_ref = new interface_modifiers(p_interface_modifier);
			p_interface_modifier.parent = p_interface_modifiers_ref;
			Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifiers.production_kind.g_interface_modifiers_1, p_interface_modifiers_ref);
			return p_interface_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-modifiers: interface-modifiers interface-modifier

		//

		public interface_modifiers interface_modifiers_2 (interface_modifiers p_interface_modifiers, interface_modifier p_interface_modifier)
		{
			interface_modifiers p_interface_modifiers_ref = new interface_modifiers(p_interface_modifiers, p_interface_modifier);
			p_interface_modifiers.parent = p_interface_modifiers_ref;
			p_interface_modifier.parent = p_interface_modifiers_ref;
			Raise_interface_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifiers.production_kind.g_interface_modifiers_2, p_interface_modifiers_ref);
			return p_interface_modifiers_ref;
		}
		#endregion
	};
}
