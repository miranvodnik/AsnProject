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
	// class associated with syntax rule field-modifiers
	//

	[DataContract]
	public class	field_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule field-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule field-modifiers
		{
			g_field_modifiers_1 = 1,	// field-modifier

			g_field_modifiers_2 = 2,	// field-modifiers field-modifier

		};
		#endregion
		#region production markers associated with the syntax rule field-modifiers

		// markers associated with production: field-modifiers -> field-modifier

		public enum production_marker_1 : ushort
		{
			m_field_modifier,
			final
		};

		// markers associated with production: field-modifiers -> field-modifiers field-modifier

		public enum production_marker_2 : ushort
		{
			m_field_modifiers,
			m_field_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule field-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule field-modifiers

		//
		// Constructor associated with the following production(s)
		// field-modifiers -> field-modifier

		//

		public field_modifiers (field_modifier p_field_modifier) : base ((uint) ProductionID._field_modifiers_ID, (uint) production_kind.g_field_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_field_modifier = p_field_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// field-modifiers -> field-modifiers field-modifier

		//

		public field_modifiers (field_modifiers p_field_modifiers, field_modifier p_field_modifier) : base ((uint) ProductionID._field_modifiers_ID, (uint) production_kind.g_field_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_field_modifiers = p_field_modifiers;
			children[1] = m_field_modifier = p_field_modifier;
		}

		public field_modifiers () { }

		// Copy constructor

		public field_modifiers (field_modifiers p_field_modifiers) : base (p_field_modifiers.id, p_field_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_field_modifiers.appInfo;
			switch ((production_kind) p_field_modifiers.kind)
			{
				case production_kind.g_field_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_field_modifier = (p_field_modifiers.m_field_modifier != null) ? new field_modifier (p_field_modifiers.m_field_modifier) : null) != null) m_field_modifier.parent = this;
					break;
				case production_kind.g_field_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_field_modifiers = (p_field_modifiers.m_field_modifiers != null) ? new field_modifiers (p_field_modifiers.m_field_modifiers) : null) != null) m_field_modifiers.parent = this;
					if ((children [1] = m_field_modifier = (p_field_modifiers.m_field_modifier != null) ? new field_modifier (p_field_modifiers.m_field_modifier) : null) != null) m_field_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "field_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new field_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_field_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule field-modifiers

		// Content changing function(s) associated with production(s) of syntax rule field-modifiers

		//
		// Content changing function associated with following production(s)
		// field-modifiers -> field-modifier

		//

		public void change(field_modifier p_field_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_field_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_field_modifier = p_field_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// field-modifiers -> field-modifiers field-modifier

		//

		public void change(field_modifiers p_field_modifiers, field_modifier p_field_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_field_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_field_modifiers = p_field_modifiers;
			children [1] = m_field_modifier = p_field_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule field-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_field_modifier != null) && node.m_field_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule field-modifiers

		//
		// emit production tree node associated with any production of syntax rule field-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_field_modifiers_1:
						// emit syntax tree node associated with production
						// field-modifiers: field-modifier

						s += " " + node.m_field_modifier.Emit (depth - 1);
						break;
					case production_kind.g_field_modifiers_2:
						// emit syntax tree node associated with production
						// field-modifiers: field-modifiers field-modifier

						s += " " + node.m_field_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule field-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "field_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_field_modifiers_1:
						// emit syntax tree node associated with production
						// field-modifiers: field-modifier

						str += node.m_field_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_field_modifiers_2:
						// emit syntax tree node associated with production
						// field-modifiers: field-modifiers field-modifier

						str += ' ';
						str += node.m_field_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule field-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule field-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					field_modifiers.production_kind kind = (field_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case field_modifiers.production_kind.g_field_modifiers_1:
							// traverse syntax tree node associated with production
							// field-modifiers: field-modifier

							node.m_field_modifier.Visit (visitor, appData);
							break;
						case field_modifiers.production_kind.g_field_modifiers_2:
							// traverse syntax tree node associated with production
							// field-modifiers: field-modifiers field-modifier

							node.m_field_modifier.Visit (visitor, appData);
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
			for (field_modifiers node = this; node != null; node = node.m_field_modifiers)
			{
				node.parent = parent;
				node.m_field_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule field-modifiers
		//

		public void _init ()
		{
			m_field_modifier = null;
			m_field_modifiers = null;
		}

		public delegate object IteratorDelegate (field_modifiers p_field_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<field_modifiers> stack = new Stack<field_modifiers> ();
			field_modifiers p_field_modifiers;
			for (p_field_modifiers = this; p_field_modifiers != null; p_field_modifiers = p_field_modifiers.m_field_modifiers)
				stack.Push (p_field_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule field-modifiers

		// counter of all nodes associated with syntax rule field-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule field-modifiers
		[DataMember (Name = "m_field_modifier")] public field_modifier m_field_modifier { get; private set; }
		[DataMember (Name = "m_field_modifiers")] public field_modifiers m_field_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule field-modifiers

		// delegate function (callback) prototype associated with syntax rule field-modifiers
		public delegate bool field_modifiers_Callback (SyntaxTreeCallbackReason reason, field_modifiers.production_kind kind, field_modifiers p_field_modifiers);

		// event associated with syntax rule field-modifiers
		public event field_modifiers_Callback field_modifiers_Event;

		// event trigger associated with syntax rule field-modifiers
		public bool Raise_field_modifiers_Event (SyntaxTreeCallbackReason reason, field_modifiers.production_kind kind, field_modifiers p_field_modifiers)
		{
			bool? status = field_modifiers_Event?.Invoke (reason, kind, p_field_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule field-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule field-modifiers
		//

		public void Traverse (field_modifiers p_field_modifiers)
		{
			if (p_field_modifiers.isLocked())
				return;
			if (Raise_field_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (field_modifiers.production_kind) p_field_modifiers.kind, p_field_modifiers))
				p_field_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					field_modifiers.production_kind kind = (field_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_field_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case field_modifiers.production_kind.g_field_modifiers_1:
								// traverse syntax tree node associated with production
								// field-modifiers: field-modifier

								if (Raise_field_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_field_modifier);
								node.turn_inc ();
								Raise_field_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case field_modifiers.production_kind.g_field_modifiers_2:
								// traverse syntax tree node associated with production
								// field-modifiers: field-modifiers field-modifier

								if (Raise_field_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_field_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_field_modifier);
								node.turn_inc ();
								Raise_field_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_field_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_field_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (field_modifiers.production_kind) p_field_modifiers.kind, p_field_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule field-modifiers
		//

		public void TraverseCommon (field_modifiers p_field_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_field_modifiers.kind, p_field_modifiers))
				p_field_modifiers.Iterate (null, (node, appData) =>
				{
					field_modifiers.production_kind kind = (field_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case field_modifiers.production_kind.g_field_modifiers_1:
							// traverse syntax tree node associated with production
							// field-modifiers: field-modifier

							TraverseCommon (node.m_field_modifier);
							break;
						case field_modifiers.production_kind.g_field_modifiers_2:
							// traverse syntax tree node associated with production
							// field-modifiers: field-modifiers field-modifier

							TraverseCommon (node.m_field_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_field_modifiers.kind, p_field_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule field-modifiers

		//
		// create syntax tree node associated with production
		// field-modifiers: field-modifier

		//

		public field_modifiers field_modifiers_1 (field_modifier p_field_modifier)
		{
			field_modifiers p_field_modifiers_ref = new field_modifiers(p_field_modifier);
			p_field_modifier.parent = p_field_modifiers_ref;
			Raise_field_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifiers.production_kind.g_field_modifiers_1, p_field_modifiers_ref);
			return p_field_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifiers: field-modifiers field-modifier

		//

		public field_modifiers field_modifiers_2 (field_modifiers p_field_modifiers, field_modifier p_field_modifier)
		{
			field_modifiers p_field_modifiers_ref = new field_modifiers(p_field_modifiers, p_field_modifier);
			p_field_modifiers.parent = p_field_modifiers_ref;
			p_field_modifier.parent = p_field_modifiers_ref;
			Raise_field_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifiers.production_kind.g_field_modifiers_2, p_field_modifiers_ref);
			return p_field_modifiers_ref;
		}
		#endregion
	};
}
