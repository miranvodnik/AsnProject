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
	// class associated with syntax rule tuple-type-element-set
	//

	[DataContract]
	public class	tuple_type_element_set : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule tuple-type-element-set
		public enum production_kind : ushort	// enumerated production(s) of syntax rule tuple-type-element-set
		{
			g_tuple_type_element_set_1 = 1,	// tuple-type-element

			g_tuple_type_element_set_2 = 2,	// tuple-type-element-set ',' tuple-type-element Left

		};
		#endregion
		#region production markers associated with the syntax rule tuple-type-element-set

		// markers associated with production: tuple-type-element-set -> tuple-type-element

		public enum production_marker_1 : ushort
		{
			m_tuple_type_element,
			final
		};

		// markers associated with production: tuple-type-element-set -> tuple-type-element-set ',' tuple-type-element Left

		public enum production_marker_2 : ushort
		{
			m_tuple_type_element_set,
			m_tuple_type_element,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule tuple-type-element-set

		// Constructor declaration(s) associated with production(s) of syntax rule tuple-type-element-set

		//
		// Constructor associated with the following production(s)
		// tuple-type-element-set -> tuple-type-element

		//

		public tuple_type_element_set (tuple_type_element p_tuple_type_element) : base ((uint) ProductionID._tuple_type_element_set_ID, (uint) production_kind.g_tuple_type_element_set_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_tuple_type_element = p_tuple_type_element;
		}

		//
		// Constructor associated with the following production(s)
		// tuple-type-element-set -> tuple-type-element-set ',' tuple-type-element Left

		//

		public tuple_type_element_set (tuple_type_element_set p_tuple_type_element_set, SyntaxTreeToken p_token, tuple_type_element p_tuple_type_element) : base ((uint) ProductionID._tuple_type_element_set_ID, (uint) production_kind.g_tuple_type_element_set_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_tuple_type_element_set = p_tuple_type_element_set;
			children[1] = m_comma = p_token;
			children[2] = m_tuple_type_element = p_tuple_type_element;
		}

		public tuple_type_element_set () { }

		// Copy constructor

		public tuple_type_element_set (tuple_type_element_set p_tuple_type_element_set) : base (p_tuple_type_element_set.id, p_tuple_type_element_set.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_tuple_type_element_set.appInfo;
			switch ((production_kind) p_tuple_type_element_set.kind)
			{
				case production_kind.g_tuple_type_element_set_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_tuple_type_element = (p_tuple_type_element_set.m_tuple_type_element != null) ? new tuple_type_element (p_tuple_type_element_set.m_tuple_type_element) : null) != null) m_tuple_type_element.parent = this;
					break;
				case production_kind.g_tuple_type_element_set_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_tuple_type_element_set = (p_tuple_type_element_set.m_tuple_type_element_set != null) ? new tuple_type_element_set (p_tuple_type_element_set.m_tuple_type_element_set) : null) != null) m_tuple_type_element_set.parent = this;
					if ((children [1] = m_comma = (p_tuple_type_element_set.m_comma != null) ? new SyntaxTreeToken (p_tuple_type_element_set.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_tuple_type_element = (p_tuple_type_element_set.m_tuple_type_element != null) ? new tuple_type_element (p_tuple_type_element_set.m_tuple_type_element) : null) != null) m_tuple_type_element.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "tuple_type_element_set" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new tuple_type_element_set (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_tuple_type_element?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule tuple-type-element-set

		// Content changing function(s) associated with production(s) of syntax rule tuple-type-element-set

		//
		// Content changing function associated with following production(s)
		// tuple-type-element-set -> tuple-type-element

		//

		public void change(tuple_type_element p_tuple_type_element)
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_type_element_set_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_tuple_type_element = p_tuple_type_element;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// tuple-type-element-set -> tuple-type-element-set ',' tuple-type-element Left

		//

		public void change(tuple_type_element_set p_tuple_type_element_set, SyntaxTreeToken p_token, tuple_type_element p_tuple_type_element)
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_type_element_set_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_tuple_type_element_set = p_tuple_type_element_set;
			children [1] = m_comma = p_token;
			children [2] = m_tuple_type_element = p_tuple_type_element;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule tuple-type-element-set
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_tuple_type_element != null) && node.m_tuple_type_element.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule tuple-type-element-set

		//
		// emit production tree node associated with any production of syntax rule tuple-type-element-set
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_tuple_type_element_set_1:
						// emit syntax tree node associated with production
						// tuple-type-element-set: tuple-type-element

						s += " " + node.m_tuple_type_element.Emit (depth - 1);
						break;
					case production_kind.g_tuple_type_element_set_2:
						// emit syntax tree node associated with production
						// tuple-type-element-set: tuple-type-element-set ',' tuple-type-element Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_tuple_type_element.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule tuple-type-element-set
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "tuple_type_element_set (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_tuple_type_element_set_1:
						// emit syntax tree node associated with production
						// tuple-type-element-set: tuple-type-element

						str += node.m_tuple_type_element.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_tuple_type_element_set_2:
						// emit syntax tree node associated with production
						// tuple-type-element-set: tuple-type-element-set ',' tuple-type-element Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_tuple_type_element.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule tuple-type-element-set

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-type-element-set with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					tuple_type_element_set.production_kind kind = (tuple_type_element_set.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case tuple_type_element_set.production_kind.g_tuple_type_element_set_1:
							// traverse syntax tree node associated with production
							// tuple-type-element-set: tuple-type-element

							node.m_tuple_type_element.Visit (visitor, appData);
							break;
						case tuple_type_element_set.production_kind.g_tuple_type_element_set_2:
							// traverse syntax tree node associated with production
							// tuple-type-element-set: tuple-type-element-set ',' tuple-type-element Left

							node.m_comma.Visit (visitor, appData);
							node.m_tuple_type_element.Visit (visitor, appData);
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
			for (tuple_type_element_set node = this; node != null; node = node.m_tuple_type_element_set)
			{
				node.parent = parent;
				node.m_tuple_type_element?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule tuple-type-element-set
		//

		public void _init ()
		{
			m_tuple_type_element = null;
			m_tuple_type_element_set = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (tuple_type_element_set p_tuple_type_element_set, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<tuple_type_element_set> stack = new Stack<tuple_type_element_set> ();
			tuple_type_element_set p_tuple_type_element_set;
			for (p_tuple_type_element_set = this; p_tuple_type_element_set != null; p_tuple_type_element_set = p_tuple_type_element_set.m_tuple_type_element_set)
				stack.Push (p_tuple_type_element_set);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule tuple-type-element-set

		// counter of all nodes associated with syntax rule tuple-type-element-set
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule tuple-type-element-set
		[DataMember (Name = "m_tuple_type_element")] public tuple_type_element m_tuple_type_element { get; private set; }
		[DataMember (Name = "m_tuple_type_element_set")] public tuple_type_element_set m_tuple_type_element_set { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule tuple-type-element-set

		// delegate function (callback) prototype associated with syntax rule tuple-type-element-set
		public delegate bool tuple_type_element_set_Callback (SyntaxTreeCallbackReason reason, tuple_type_element_set.production_kind kind, tuple_type_element_set p_tuple_type_element_set);

		// event associated with syntax rule tuple-type-element-set
		public event tuple_type_element_set_Callback tuple_type_element_set_Event;

		// event trigger associated with syntax rule tuple-type-element-set
		public bool Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason reason, tuple_type_element_set.production_kind kind, tuple_type_element_set p_tuple_type_element_set)
		{
			bool? status = tuple_type_element_set_Event?.Invoke (reason, kind, p_tuple_type_element_set);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule tuple-type-element-set
		//
		// traverse syntax tree node associated with any production of syntax rule tuple-type-element-set
		//

		public void Traverse (tuple_type_element_set p_tuple_type_element_set)
		{
			if (p_tuple_type_element_set.isLocked())
				return;
			if (Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (tuple_type_element_set.production_kind) p_tuple_type_element_set.kind, p_tuple_type_element_set))
				p_tuple_type_element_set.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					tuple_type_element_set.production_kind kind = (tuple_type_element_set.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case tuple_type_element_set.production_kind.g_tuple_type_element_set_1:
								// traverse syntax tree node associated with production
								// tuple-type-element-set: tuple-type-element

								if (Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_tuple_type_element);
								node.turn_inc ();
								Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case tuple_type_element_set.production_kind.g_tuple_type_element_set_2:
								// traverse syntax tree node associated with production
								// tuple-type-element-set: tuple-type-element-set ',' tuple-type-element Left

								if (Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_tuple_type_element);
								node.turn_inc ();
								Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (tuple_type_element_set.production_kind) p_tuple_type_element_set.kind, p_tuple_type_element_set);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-type-element-set
		//

		public void TraverseCommon (tuple_type_element_set p_tuple_type_element_set)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_tuple_type_element_set.kind, p_tuple_type_element_set))
				p_tuple_type_element_set.Iterate (null, (node, appData) =>
				{
					tuple_type_element_set.production_kind kind = (tuple_type_element_set.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case tuple_type_element_set.production_kind.g_tuple_type_element_set_1:
							// traverse syntax tree node associated with production
							// tuple-type-element-set: tuple-type-element

							TraverseCommon (node.m_tuple_type_element);
							break;
						case tuple_type_element_set.production_kind.g_tuple_type_element_set_2:
							// traverse syntax tree node associated with production
							// tuple-type-element-set: tuple-type-element-set ',' tuple-type-element Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_tuple_type_element);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_tuple_type_element_set.kind, p_tuple_type_element_set);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule tuple-type-element-set

		//
		// create syntax tree node associated with production
		// tuple-type-element-set: tuple-type-element

		//

		public tuple_type_element_set tuple_type_element_set_1 (tuple_type_element p_tuple_type_element)
		{
			tuple_type_element_set p_tuple_type_element_set_ref = new tuple_type_element_set(p_tuple_type_element);
			p_tuple_type_element.parent = p_tuple_type_element_set_ref;
			Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_type_element_set.production_kind.g_tuple_type_element_set_1, p_tuple_type_element_set_ref);
			return p_tuple_type_element_set_ref;
		}

		//
		// create syntax tree node associated with production
		// tuple-type-element-set: tuple-type-element-set ',' tuple-type-element Left

		//

		public tuple_type_element_set tuple_type_element_set_2 (tuple_type_element_set p_tuple_type_element_set, SyntaxTreeToken p_token, tuple_type_element p_tuple_type_element)
		{
			tuple_type_element_set p_tuple_type_element_set_ref = new tuple_type_element_set(p_tuple_type_element_set, p_token, p_tuple_type_element);
			p_tuple_type_element_set.parent = p_tuple_type_element_set_ref;
			p_token.parent = p_tuple_type_element_set_ref;
			p_tuple_type_element.parent = p_tuple_type_element_set_ref;
			Raise_tuple_type_element_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_type_element_set.production_kind.g_tuple_type_element_set_2, p_tuple_type_element_set_ref);
			return p_tuple_type_element_set_ref;
		}
		#endregion
	};
}
