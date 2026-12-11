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
	// class associated with syntax rule stackalloc-element-initializer-set
	//

	[DataContract]
	public class	stackalloc_element_initializer_set : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule stackalloc-element-initializer-set
		public enum production_kind : ushort	// enumerated production(s) of syntax rule stackalloc-element-initializer-set
		{
			g_stackalloc_element_initializer_set_1 = 1,	// stackalloc-element-initializer

			g_stackalloc_element_initializer_set_2 = 2,	// stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

		};
		#endregion
		#region production markers associated with the syntax rule stackalloc-element-initializer-set

		// markers associated with production: stackalloc-element-initializer-set -> stackalloc-element-initializer

		public enum production_marker_1 : ushort
		{
			m_stackalloc_element_initializer,
			final
		};

		// markers associated with production: stackalloc-element-initializer-set -> stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

		public enum production_marker_2 : ushort
		{
			m_stackalloc_element_initializer_set,
			m_stackalloc_element_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule stackalloc-element-initializer-set

		// Constructor declaration(s) associated with production(s) of syntax rule stackalloc-element-initializer-set

		//
		// Constructor associated with the following production(s)
		// stackalloc-element-initializer-set -> stackalloc-element-initializer

		//

		public stackalloc_element_initializer_set (stackalloc_element_initializer p_stackalloc_element_initializer) : base ((uint) ProductionID._stackalloc_element_initializer_set_ID, (uint) production_kind.g_stackalloc_element_initializer_set_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_stackalloc_element_initializer = p_stackalloc_element_initializer;
		}

		//
		// Constructor associated with the following production(s)
		// stackalloc-element-initializer-set -> stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

		//

		public stackalloc_element_initializer_set (stackalloc_element_initializer_set p_stackalloc_element_initializer_set, SyntaxTreeToken p_token, stackalloc_element_initializer p_stackalloc_element_initializer) : base ((uint) ProductionID._stackalloc_element_initializer_set_ID, (uint) production_kind.g_stackalloc_element_initializer_set_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_stackalloc_element_initializer_set = p_stackalloc_element_initializer_set;
			children[1] = m_comma = p_token;
			children[2] = m_stackalloc_element_initializer = p_stackalloc_element_initializer;
		}

		public stackalloc_element_initializer_set () { }

		// Copy constructor

		public stackalloc_element_initializer_set (stackalloc_element_initializer_set p_stackalloc_element_initializer_set) : base (p_stackalloc_element_initializer_set.id, p_stackalloc_element_initializer_set.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_stackalloc_element_initializer_set.appInfo;
			switch ((production_kind) p_stackalloc_element_initializer_set.kind)
			{
				case production_kind.g_stackalloc_element_initializer_set_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_stackalloc_element_initializer = (p_stackalloc_element_initializer_set.m_stackalloc_element_initializer != null) ? new stackalloc_element_initializer (p_stackalloc_element_initializer_set.m_stackalloc_element_initializer) : null) != null) m_stackalloc_element_initializer.parent = this;
					break;
				case production_kind.g_stackalloc_element_initializer_set_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_stackalloc_element_initializer_set = (p_stackalloc_element_initializer_set.m_stackalloc_element_initializer_set != null) ? new stackalloc_element_initializer_set (p_stackalloc_element_initializer_set.m_stackalloc_element_initializer_set) : null) != null) m_stackalloc_element_initializer_set.parent = this;
					if ((children [1] = m_comma = (p_stackalloc_element_initializer_set.m_comma != null) ? new SyntaxTreeToken (p_stackalloc_element_initializer_set.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_stackalloc_element_initializer = (p_stackalloc_element_initializer_set.m_stackalloc_element_initializer != null) ? new stackalloc_element_initializer (p_stackalloc_element_initializer_set.m_stackalloc_element_initializer) : null) != null) m_stackalloc_element_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "stackalloc_element_initializer_set" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new stackalloc_element_initializer_set (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_stackalloc_element_initializer?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule stackalloc-element-initializer-set

		// Content changing function(s) associated with production(s) of syntax rule stackalloc-element-initializer-set

		//
		// Content changing function associated with following production(s)
		// stackalloc-element-initializer-set -> stackalloc-element-initializer

		//

		public void change(stackalloc_element_initializer p_stackalloc_element_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_stackalloc_element_initializer_set_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_stackalloc_element_initializer = p_stackalloc_element_initializer;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// stackalloc-element-initializer-set -> stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

		//

		public void change(stackalloc_element_initializer_set p_stackalloc_element_initializer_set, SyntaxTreeToken p_token, stackalloc_element_initializer p_stackalloc_element_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_stackalloc_element_initializer_set_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_stackalloc_element_initializer_set = p_stackalloc_element_initializer_set;
			children [1] = m_comma = p_token;
			children [2] = m_stackalloc_element_initializer = p_stackalloc_element_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule stackalloc-element-initializer-set
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_stackalloc_element_initializer != null) && node.m_stackalloc_element_initializer.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule stackalloc-element-initializer-set

		//
		// emit production tree node associated with any production of syntax rule stackalloc-element-initializer-set
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_stackalloc_element_initializer_set_1:
						// emit syntax tree node associated with production
						// stackalloc-element-initializer-set: stackalloc-element-initializer

						s += " " + node.m_stackalloc_element_initializer.Emit (depth - 1);
						break;
					case production_kind.g_stackalloc_element_initializer_set_2:
						// emit syntax tree node associated with production
						// stackalloc-element-initializer-set: stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_stackalloc_element_initializer.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule stackalloc-element-initializer-set
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "stackalloc_element_initializer_set (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_stackalloc_element_initializer_set_1:
						// emit syntax tree node associated with production
						// stackalloc-element-initializer-set: stackalloc-element-initializer

						str += node.m_stackalloc_element_initializer.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_stackalloc_element_initializer_set_2:
						// emit syntax tree node associated with production
						// stackalloc-element-initializer-set: stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_stackalloc_element_initializer.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule stackalloc-element-initializer-set

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-element-initializer-set with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					stackalloc_element_initializer_set.production_kind kind = (stackalloc_element_initializer_set.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case stackalloc_element_initializer_set.production_kind.g_stackalloc_element_initializer_set_1:
							// traverse syntax tree node associated with production
							// stackalloc-element-initializer-set: stackalloc-element-initializer

							node.m_stackalloc_element_initializer.Visit (visitor, appData);
							break;
						case stackalloc_element_initializer_set.production_kind.g_stackalloc_element_initializer_set_2:
							// traverse syntax tree node associated with production
							// stackalloc-element-initializer-set: stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

							node.m_comma.Visit (visitor, appData);
							node.m_stackalloc_element_initializer.Visit (visitor, appData);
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
			for (stackalloc_element_initializer_set node = this; node != null; node = node.m_stackalloc_element_initializer_set)
			{
				node.parent = parent;
				node.m_stackalloc_element_initializer?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule stackalloc-element-initializer-set
		//

		public void _init ()
		{
			m_stackalloc_element_initializer = null;
			m_stackalloc_element_initializer_set = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (stackalloc_element_initializer_set p_stackalloc_element_initializer_set, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<stackalloc_element_initializer_set> stack = new Stack<stackalloc_element_initializer_set> ();
			stackalloc_element_initializer_set p_stackalloc_element_initializer_set;
			for (p_stackalloc_element_initializer_set = this; p_stackalloc_element_initializer_set != null; p_stackalloc_element_initializer_set = p_stackalloc_element_initializer_set.m_stackalloc_element_initializer_set)
				stack.Push (p_stackalloc_element_initializer_set);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule stackalloc-element-initializer-set

		// counter of all nodes associated with syntax rule stackalloc-element-initializer-set
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule stackalloc-element-initializer-set
		[DataMember (Name = "m_stackalloc_element_initializer")] public stackalloc_element_initializer m_stackalloc_element_initializer { get; private set; }
		[DataMember (Name = "m_stackalloc_element_initializer_set")] public stackalloc_element_initializer_set m_stackalloc_element_initializer_set { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule stackalloc-element-initializer-set

		// delegate function (callback) prototype associated with syntax rule stackalloc-element-initializer-set
		public delegate bool stackalloc_element_initializer_set_Callback (SyntaxTreeCallbackReason reason, stackalloc_element_initializer_set.production_kind kind, stackalloc_element_initializer_set p_stackalloc_element_initializer_set);

		// event associated with syntax rule stackalloc-element-initializer-set
		public event stackalloc_element_initializer_set_Callback stackalloc_element_initializer_set_Event;

		// event trigger associated with syntax rule stackalloc-element-initializer-set
		public bool Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason reason, stackalloc_element_initializer_set.production_kind kind, stackalloc_element_initializer_set p_stackalloc_element_initializer_set)
		{
			bool? status = stackalloc_element_initializer_set_Event?.Invoke (reason, kind, p_stackalloc_element_initializer_set);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule stackalloc-element-initializer-set
		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-element-initializer-set
		//

		public void Traverse (stackalloc_element_initializer_set p_stackalloc_element_initializer_set)
		{
			if (p_stackalloc_element_initializer_set.isLocked())
				return;
			if (Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (stackalloc_element_initializer_set.production_kind) p_stackalloc_element_initializer_set.kind, p_stackalloc_element_initializer_set))
				p_stackalloc_element_initializer_set.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					stackalloc_element_initializer_set.production_kind kind = (stackalloc_element_initializer_set.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case stackalloc_element_initializer_set.production_kind.g_stackalloc_element_initializer_set_1:
								// traverse syntax tree node associated with production
								// stackalloc-element-initializer-set: stackalloc-element-initializer

								if (Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_stackalloc_element_initializer);
								node.turn_inc ();
								Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case stackalloc_element_initializer_set.production_kind.g_stackalloc_element_initializer_set_2:
								// traverse syntax tree node associated with production
								// stackalloc-element-initializer-set: stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

								if (Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_stackalloc_element_initializer);
								node.turn_inc ();
								Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (stackalloc_element_initializer_set.production_kind) p_stackalloc_element_initializer_set.kind, p_stackalloc_element_initializer_set);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-element-initializer-set
		//

		public void TraverseCommon (stackalloc_element_initializer_set p_stackalloc_element_initializer_set)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_stackalloc_element_initializer_set.kind, p_stackalloc_element_initializer_set))
				p_stackalloc_element_initializer_set.Iterate (null, (node, appData) =>
				{
					stackalloc_element_initializer_set.production_kind kind = (stackalloc_element_initializer_set.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case stackalloc_element_initializer_set.production_kind.g_stackalloc_element_initializer_set_1:
							// traverse syntax tree node associated with production
							// stackalloc-element-initializer-set: stackalloc-element-initializer

							TraverseCommon (node.m_stackalloc_element_initializer);
							break;
						case stackalloc_element_initializer_set.production_kind.g_stackalloc_element_initializer_set_2:
							// traverse syntax tree node associated with production
							// stackalloc-element-initializer-set: stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_stackalloc_element_initializer);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_stackalloc_element_initializer_set.kind, p_stackalloc_element_initializer_set);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule stackalloc-element-initializer-set

		//
		// create syntax tree node associated with production
		// stackalloc-element-initializer-set: stackalloc-element-initializer

		//

		public stackalloc_element_initializer_set stackalloc_element_initializer_set_1 (stackalloc_element_initializer p_stackalloc_element_initializer)
		{
			stackalloc_element_initializer_set p_stackalloc_element_initializer_set_ref = new stackalloc_element_initializer_set(p_stackalloc_element_initializer);
			p_stackalloc_element_initializer.parent = p_stackalloc_element_initializer_set_ref;
			Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, stackalloc_element_initializer_set.production_kind.g_stackalloc_element_initializer_set_1, p_stackalloc_element_initializer_set_ref);
			return p_stackalloc_element_initializer_set_ref;
		}

		//
		// create syntax tree node associated with production
		// stackalloc-element-initializer-set: stackalloc-element-initializer-set ',' stackalloc-element-initializer Left

		//

		public stackalloc_element_initializer_set stackalloc_element_initializer_set_2 (stackalloc_element_initializer_set p_stackalloc_element_initializer_set, SyntaxTreeToken p_token, stackalloc_element_initializer p_stackalloc_element_initializer)
		{
			stackalloc_element_initializer_set p_stackalloc_element_initializer_set_ref = new stackalloc_element_initializer_set(p_stackalloc_element_initializer_set, p_token, p_stackalloc_element_initializer);
			p_stackalloc_element_initializer_set.parent = p_stackalloc_element_initializer_set_ref;
			p_token.parent = p_stackalloc_element_initializer_set_ref;
			p_stackalloc_element_initializer.parent = p_stackalloc_element_initializer_set_ref;
			Raise_stackalloc_element_initializer_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, stackalloc_element_initializer_set.production_kind.g_stackalloc_element_initializer_set_2, p_stackalloc_element_initializer_set_ref);
			return p_stackalloc_element_initializer_set_ref;
		}
		#endregion
	};
}
