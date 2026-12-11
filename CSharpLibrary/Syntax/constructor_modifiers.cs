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
	// class associated with syntax rule constructor-modifiers
	//

	[DataContract]
	public class	constructor_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constructor-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constructor-modifiers
		{
			g_constructor_modifiers_1 = 1,	// constructor-modifier

			g_constructor_modifiers_2 = 2,	// constructor-modifiers constructor-modifier

		};
		#endregion
		#region production markers associated with the syntax rule constructor-modifiers

		// markers associated with production: constructor-modifiers -> constructor-modifier

		public enum production_marker_1 : ushort
		{
			m_constructor_modifier,
			final
		};

		// markers associated with production: constructor-modifiers -> constructor-modifiers constructor-modifier

		public enum production_marker_2 : ushort
		{
			m_constructor_modifiers,
			m_constructor_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constructor-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule constructor-modifiers

		//
		// Constructor associated with the following production(s)
		// constructor-modifiers -> constructor-modifier

		//

		public constructor_modifiers (constructor_modifier p_constructor_modifier) : base ((uint) ProductionID._constructor_modifiers_ID, (uint) production_kind.g_constructor_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constructor_modifier = p_constructor_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// constructor-modifiers -> constructor-modifiers constructor-modifier

		//

		public constructor_modifiers (constructor_modifiers p_constructor_modifiers, constructor_modifier p_constructor_modifier) : base ((uint) ProductionID._constructor_modifiers_ID, (uint) production_kind.g_constructor_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_constructor_modifiers = p_constructor_modifiers;
			children[1] = m_constructor_modifier = p_constructor_modifier;
		}

		public constructor_modifiers () { }

		// Copy constructor

		public constructor_modifiers (constructor_modifiers p_constructor_modifiers) : base (p_constructor_modifiers.id, p_constructor_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constructor_modifiers.appInfo;
			switch ((production_kind) p_constructor_modifiers.kind)
			{
				case production_kind.g_constructor_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constructor_modifier = (p_constructor_modifiers.m_constructor_modifier != null) ? new constructor_modifier (p_constructor_modifiers.m_constructor_modifier) : null) != null) m_constructor_modifier.parent = this;
					break;
				case production_kind.g_constructor_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_constructor_modifiers = (p_constructor_modifiers.m_constructor_modifiers != null) ? new constructor_modifiers (p_constructor_modifiers.m_constructor_modifiers) : null) != null) m_constructor_modifiers.parent = this;
					if ((children [1] = m_constructor_modifier = (p_constructor_modifiers.m_constructor_modifier != null) ? new constructor_modifier (p_constructor_modifiers.m_constructor_modifier) : null) != null) m_constructor_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constructor_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constructor_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_constructor_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constructor-modifiers

		// Content changing function(s) associated with production(s) of syntax rule constructor-modifiers

		//
		// Content changing function associated with following production(s)
		// constructor-modifiers -> constructor-modifier

		//

		public void change(constructor_modifier p_constructor_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constructor_modifier = p_constructor_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// constructor-modifiers -> constructor-modifiers constructor-modifier

		//

		public void change(constructor_modifiers p_constructor_modifiers, constructor_modifier p_constructor_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_constructor_modifiers = p_constructor_modifiers;
			children [1] = m_constructor_modifier = p_constructor_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constructor-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_constructor_modifier != null) && node.m_constructor_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constructor-modifiers

		//
		// emit production tree node associated with any production of syntax rule constructor-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_constructor_modifiers_1:
						// emit syntax tree node associated with production
						// constructor-modifiers: constructor-modifier

						s += " " + node.m_constructor_modifier.Emit (depth - 1);
						break;
					case production_kind.g_constructor_modifiers_2:
						// emit syntax tree node associated with production
						// constructor-modifiers: constructor-modifiers constructor-modifier

						s += " " + node.m_constructor_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constructor-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "constructor_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_constructor_modifiers_1:
						// emit syntax tree node associated with production
						// constructor-modifiers: constructor-modifier

						str += node.m_constructor_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_constructor_modifiers_2:
						// emit syntax tree node associated with production
						// constructor-modifiers: constructor-modifiers constructor-modifier

						str += ' ';
						str += node.m_constructor_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constructor-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					constructor_modifiers.production_kind kind = (constructor_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case constructor_modifiers.production_kind.g_constructor_modifiers_1:
							// traverse syntax tree node associated with production
							// constructor-modifiers: constructor-modifier

							node.m_constructor_modifier.Visit (visitor, appData);
							break;
						case constructor_modifiers.production_kind.g_constructor_modifiers_2:
							// traverse syntax tree node associated with production
							// constructor-modifiers: constructor-modifiers constructor-modifier

							node.m_constructor_modifier.Visit (visitor, appData);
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
			for (constructor_modifiers node = this; node != null; node = node.m_constructor_modifiers)
			{
				node.parent = parent;
				node.m_constructor_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule constructor-modifiers
		//

		public void _init ()
		{
			m_constructor_modifier = null;
			m_constructor_modifiers = null;
		}

		public delegate object IteratorDelegate (constructor_modifiers p_constructor_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<constructor_modifiers> stack = new Stack<constructor_modifiers> ();
			constructor_modifiers p_constructor_modifiers;
			for (p_constructor_modifiers = this; p_constructor_modifiers != null; p_constructor_modifiers = p_constructor_modifiers.m_constructor_modifiers)
				stack.Push (p_constructor_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constructor-modifiers

		// counter of all nodes associated with syntax rule constructor-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constructor-modifiers
		[DataMember (Name = "m_constructor_modifier")] public constructor_modifier m_constructor_modifier { get; private set; }
		[DataMember (Name = "m_constructor_modifiers")] public constructor_modifiers m_constructor_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constructor-modifiers

		// delegate function (callback) prototype associated with syntax rule constructor-modifiers
		public delegate bool constructor_modifiers_Callback (SyntaxTreeCallbackReason reason, constructor_modifiers.production_kind kind, constructor_modifiers p_constructor_modifiers);

		// event associated with syntax rule constructor-modifiers
		public event constructor_modifiers_Callback constructor_modifiers_Event;

		// event trigger associated with syntax rule constructor-modifiers
		public bool Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason reason, constructor_modifiers.production_kind kind, constructor_modifiers p_constructor_modifiers)
		{
			bool? status = constructor_modifiers_Event?.Invoke (reason, kind, p_constructor_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constructor-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule constructor-modifiers
		//

		public void Traverse (constructor_modifiers p_constructor_modifiers)
		{
			if (p_constructor_modifiers.isLocked())
				return;
			if (Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (constructor_modifiers.production_kind) p_constructor_modifiers.kind, p_constructor_modifiers))
				p_constructor_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					constructor_modifiers.production_kind kind = (constructor_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case constructor_modifiers.production_kind.g_constructor_modifiers_1:
								// traverse syntax tree node associated with production
								// constructor-modifiers: constructor-modifier

								if (Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_constructor_modifier);
								node.turn_inc ();
								Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case constructor_modifiers.production_kind.g_constructor_modifiers_2:
								// traverse syntax tree node associated with production
								// constructor-modifiers: constructor-modifiers constructor-modifier

								if (Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_constructor_modifier);
								node.turn_inc ();
								Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (constructor_modifiers.production_kind) p_constructor_modifiers.kind, p_constructor_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-modifiers
		//

		public void TraverseCommon (constructor_modifiers p_constructor_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_constructor_modifiers.kind, p_constructor_modifiers))
				p_constructor_modifiers.Iterate (null, (node, appData) =>
				{
					constructor_modifiers.production_kind kind = (constructor_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case constructor_modifiers.production_kind.g_constructor_modifiers_1:
							// traverse syntax tree node associated with production
							// constructor-modifiers: constructor-modifier

							TraverseCommon (node.m_constructor_modifier);
							break;
						case constructor_modifiers.production_kind.g_constructor_modifiers_2:
							// traverse syntax tree node associated with production
							// constructor-modifiers: constructor-modifiers constructor-modifier

							TraverseCommon (node.m_constructor_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_constructor_modifiers.kind, p_constructor_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constructor-modifiers

		//
		// create syntax tree node associated with production
		// constructor-modifiers: constructor-modifier

		//

		public constructor_modifiers constructor_modifiers_1 (constructor_modifier p_constructor_modifier)
		{
			constructor_modifiers p_constructor_modifiers_ref = new constructor_modifiers(p_constructor_modifier);
			p_constructor_modifier.parent = p_constructor_modifiers_ref;
			Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_modifiers.production_kind.g_constructor_modifiers_1, p_constructor_modifiers_ref);
			return p_constructor_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-modifiers: constructor-modifiers constructor-modifier

		//

		public constructor_modifiers constructor_modifiers_2 (constructor_modifiers p_constructor_modifiers, constructor_modifier p_constructor_modifier)
		{
			constructor_modifiers p_constructor_modifiers_ref = new constructor_modifiers(p_constructor_modifiers, p_constructor_modifier);
			p_constructor_modifiers.parent = p_constructor_modifiers_ref;
			p_constructor_modifier.parent = p_constructor_modifiers_ref;
			Raise_constructor_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_modifiers.production_kind.g_constructor_modifiers_2, p_constructor_modifiers_ref);
			return p_constructor_modifiers_ref;
		}
		#endregion
	};
}
