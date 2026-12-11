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
	// class associated with syntax rule class-modifiers
	//

	[DataContract]
	public class	class_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule class-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule class-modifiers
		{
			g_class_modifiers_1 = 1,	// class-modifier

			g_class_modifiers_2 = 2,	// class-modifiers class-modifier

		};
		#endregion
		#region production markers associated with the syntax rule class-modifiers

		// markers associated with production: class-modifiers -> class-modifier

		public enum production_marker_1 : ushort
		{
			m_class_modifier,
			final
		};

		// markers associated with production: class-modifiers -> class-modifiers class-modifier

		public enum production_marker_2 : ushort
		{
			m_class_modifiers,
			m_class_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule class-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule class-modifiers

		//
		// Constructor associated with the following production(s)
		// class-modifiers -> class-modifier

		//

		public class_modifiers (class_modifier p_class_modifier) : base ((uint) ProductionID._class_modifiers_ID, (uint) production_kind.g_class_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_class_modifier = p_class_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// class-modifiers -> class-modifiers class-modifier

		//

		public class_modifiers (class_modifiers p_class_modifiers, class_modifier p_class_modifier) : base ((uint) ProductionID._class_modifiers_ID, (uint) production_kind.g_class_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_class_modifiers = p_class_modifiers;
			children[1] = m_class_modifier = p_class_modifier;
		}

		public class_modifiers () { }

		// Copy constructor

		public class_modifiers (class_modifiers p_class_modifiers) : base (p_class_modifiers.id, p_class_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_class_modifiers.appInfo;
			switch ((production_kind) p_class_modifiers.kind)
			{
				case production_kind.g_class_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_class_modifier = (p_class_modifiers.m_class_modifier != null) ? new class_modifier (p_class_modifiers.m_class_modifier) : null) != null) m_class_modifier.parent = this;
					break;
				case production_kind.g_class_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_class_modifiers = (p_class_modifiers.m_class_modifiers != null) ? new class_modifiers (p_class_modifiers.m_class_modifiers) : null) != null) m_class_modifiers.parent = this;
					if ((children [1] = m_class_modifier = (p_class_modifiers.m_class_modifier != null) ? new class_modifier (p_class_modifiers.m_class_modifier) : null) != null) m_class_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "class_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new class_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_class_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule class-modifiers

		// Content changing function(s) associated with production(s) of syntax rule class-modifiers

		//
		// Content changing function associated with following production(s)
		// class-modifiers -> class-modifier

		//

		public void change(class_modifier p_class_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_class_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_class_modifier = p_class_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// class-modifiers -> class-modifiers class-modifier

		//

		public void change(class_modifiers p_class_modifiers, class_modifier p_class_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_class_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_class_modifiers = p_class_modifiers;
			children [1] = m_class_modifier = p_class_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule class-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_class_modifier != null) && node.m_class_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule class-modifiers

		//
		// emit production tree node associated with any production of syntax rule class-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_class_modifiers_1:
						// emit syntax tree node associated with production
						// class-modifiers: class-modifier

						s += " " + node.m_class_modifier.Emit (depth - 1);
						break;
					case production_kind.g_class_modifiers_2:
						// emit syntax tree node associated with production
						// class-modifiers: class-modifiers class-modifier

						s += " " + node.m_class_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule class-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "class_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_class_modifiers_1:
						// emit syntax tree node associated with production
						// class-modifiers: class-modifier

						str += node.m_class_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_class_modifiers_2:
						// emit syntax tree node associated with production
						// class-modifiers: class-modifiers class-modifier

						str += ' ';
						str += node.m_class_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule class-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule class-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					class_modifiers.production_kind kind = (class_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case class_modifiers.production_kind.g_class_modifiers_1:
							// traverse syntax tree node associated with production
							// class-modifiers: class-modifier

							node.m_class_modifier.Visit (visitor, appData);
							break;
						case class_modifiers.production_kind.g_class_modifiers_2:
							// traverse syntax tree node associated with production
							// class-modifiers: class-modifiers class-modifier

							node.m_class_modifier.Visit (visitor, appData);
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
			for (class_modifiers node = this; node != null; node = node.m_class_modifiers)
			{
				node.parent = parent;
				node.m_class_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule class-modifiers
		//

		public void _init ()
		{
			m_class_modifier = null;
			m_class_modifiers = null;
		}

		public delegate object IteratorDelegate (class_modifiers p_class_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<class_modifiers> stack = new Stack<class_modifiers> ();
			class_modifiers p_class_modifiers;
			for (p_class_modifiers = this; p_class_modifiers != null; p_class_modifiers = p_class_modifiers.m_class_modifiers)
				stack.Push (p_class_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule class-modifiers

		// counter of all nodes associated with syntax rule class-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule class-modifiers
		[DataMember (Name = "m_class_modifier")] public class_modifier m_class_modifier { get; private set; }
		[DataMember (Name = "m_class_modifiers")] public class_modifiers m_class_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule class-modifiers

		// delegate function (callback) prototype associated with syntax rule class-modifiers
		public delegate bool class_modifiers_Callback (SyntaxTreeCallbackReason reason, class_modifiers.production_kind kind, class_modifiers p_class_modifiers);

		// event associated with syntax rule class-modifiers
		public event class_modifiers_Callback class_modifiers_Event;

		// event trigger associated with syntax rule class-modifiers
		public bool Raise_class_modifiers_Event (SyntaxTreeCallbackReason reason, class_modifiers.production_kind kind, class_modifiers p_class_modifiers)
		{
			bool? status = class_modifiers_Event?.Invoke (reason, kind, p_class_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule class-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule class-modifiers
		//

		public void Traverse (class_modifiers p_class_modifiers)
		{
			if (p_class_modifiers.isLocked())
				return;
			if (Raise_class_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (class_modifiers.production_kind) p_class_modifiers.kind, p_class_modifiers))
				p_class_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					class_modifiers.production_kind kind = (class_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_class_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case class_modifiers.production_kind.g_class_modifiers_1:
								// traverse syntax tree node associated with production
								// class-modifiers: class-modifier

								if (Raise_class_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_class_modifier);
								node.turn_inc ();
								Raise_class_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case class_modifiers.production_kind.g_class_modifiers_2:
								// traverse syntax tree node associated with production
								// class-modifiers: class-modifiers class-modifier

								if (Raise_class_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_class_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_class_modifier);
								node.turn_inc ();
								Raise_class_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_class_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_class_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (class_modifiers.production_kind) p_class_modifiers.kind, p_class_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule class-modifiers
		//

		public void TraverseCommon (class_modifiers p_class_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_class_modifiers.kind, p_class_modifiers))
				p_class_modifiers.Iterate (null, (node, appData) =>
				{
					class_modifiers.production_kind kind = (class_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case class_modifiers.production_kind.g_class_modifiers_1:
							// traverse syntax tree node associated with production
							// class-modifiers: class-modifier

							TraverseCommon (node.m_class_modifier);
							break;
						case class_modifiers.production_kind.g_class_modifiers_2:
							// traverse syntax tree node associated with production
							// class-modifiers: class-modifiers class-modifier

							TraverseCommon (node.m_class_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_class_modifiers.kind, p_class_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule class-modifiers

		//
		// create syntax tree node associated with production
		// class-modifiers: class-modifier

		//

		public class_modifiers class_modifiers_1 (class_modifier p_class_modifier)
		{
			class_modifiers p_class_modifiers_ref = new class_modifiers(p_class_modifier);
			p_class_modifier.parent = p_class_modifiers_ref;
			Raise_class_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifiers.production_kind.g_class_modifiers_1, p_class_modifiers_ref);
			return p_class_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// class-modifiers: class-modifiers class-modifier

		//

		public class_modifiers class_modifiers_2 (class_modifiers p_class_modifiers, class_modifier p_class_modifier)
		{
			class_modifiers p_class_modifiers_ref = new class_modifiers(p_class_modifiers, p_class_modifier);
			p_class_modifiers.parent = p_class_modifiers_ref;
			p_class_modifier.parent = p_class_modifiers_ref;
			Raise_class_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifiers.production_kind.g_class_modifiers_2, p_class_modifiers_ref);
			return p_class_modifiers_ref;
		}
		#endregion
	};
}
