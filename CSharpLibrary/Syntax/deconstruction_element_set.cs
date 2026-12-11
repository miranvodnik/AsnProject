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
	// class associated with syntax rule deconstruction-element-set
	//

	[DataContract]
	public class	deconstruction_element_set : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule deconstruction-element-set
		public enum production_kind : ushort	// enumerated production(s) of syntax rule deconstruction-element-set
		{
			g_deconstruction_element_set_1 = 1,	// deconstruction-element

			g_deconstruction_element_set_2 = 2,	// deconstruction-element-set ',' deconstruction-element Left

		};
		#endregion
		#region production markers associated with the syntax rule deconstruction-element-set

		// markers associated with production: deconstruction-element-set -> deconstruction-element

		public enum production_marker_1 : ushort
		{
			m_deconstruction_element,
			final
		};

		// markers associated with production: deconstruction-element-set -> deconstruction-element-set ',' deconstruction-element Left

		public enum production_marker_2 : ushort
		{
			m_deconstruction_element_set,
			m_deconstruction_element,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule deconstruction-element-set

		// Constructor declaration(s) associated with production(s) of syntax rule deconstruction-element-set

		//
		// Constructor associated with the following production(s)
		// deconstruction-element-set -> deconstruction-element

		//

		public deconstruction_element_set (deconstruction_element p_deconstruction_element) : base ((uint) ProductionID._deconstruction_element_set_ID, (uint) production_kind.g_deconstruction_element_set_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_deconstruction_element = p_deconstruction_element;
		}

		//
		// Constructor associated with the following production(s)
		// deconstruction-element-set -> deconstruction-element-set ',' deconstruction-element Left

		//

		public deconstruction_element_set (deconstruction_element_set p_deconstruction_element_set, SyntaxTreeToken p_token, deconstruction_element p_deconstruction_element) : base ((uint) ProductionID._deconstruction_element_set_ID, (uint) production_kind.g_deconstruction_element_set_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_deconstruction_element_set = p_deconstruction_element_set;
			children[1] = m_comma = p_token;
			children[2] = m_deconstruction_element = p_deconstruction_element;
		}

		public deconstruction_element_set () { }

		// Copy constructor

		public deconstruction_element_set (deconstruction_element_set p_deconstruction_element_set) : base (p_deconstruction_element_set.id, p_deconstruction_element_set.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_deconstruction_element_set.appInfo;
			switch ((production_kind) p_deconstruction_element_set.kind)
			{
				case production_kind.g_deconstruction_element_set_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_deconstruction_element = (p_deconstruction_element_set.m_deconstruction_element != null) ? new deconstruction_element (p_deconstruction_element_set.m_deconstruction_element) : null) != null) m_deconstruction_element.parent = this;
					break;
				case production_kind.g_deconstruction_element_set_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_deconstruction_element_set = (p_deconstruction_element_set.m_deconstruction_element_set != null) ? new deconstruction_element_set (p_deconstruction_element_set.m_deconstruction_element_set) : null) != null) m_deconstruction_element_set.parent = this;
					if ((children [1] = m_comma = (p_deconstruction_element_set.m_comma != null) ? new SyntaxTreeToken (p_deconstruction_element_set.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_deconstruction_element = (p_deconstruction_element_set.m_deconstruction_element != null) ? new deconstruction_element (p_deconstruction_element_set.m_deconstruction_element) : null) != null) m_deconstruction_element.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "deconstruction_element_set" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new deconstruction_element_set (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_deconstruction_element?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule deconstruction-element-set

		// Content changing function(s) associated with production(s) of syntax rule deconstruction-element-set

		//
		// Content changing function associated with following production(s)
		// deconstruction-element-set -> deconstruction-element

		//

		public void change(deconstruction_element p_deconstruction_element)
		{
			_init ();
			this.kind = (uint) production_kind.g_deconstruction_element_set_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_deconstruction_element = p_deconstruction_element;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// deconstruction-element-set -> deconstruction-element-set ',' deconstruction-element Left

		//

		public void change(deconstruction_element_set p_deconstruction_element_set, SyntaxTreeToken p_token, deconstruction_element p_deconstruction_element)
		{
			_init ();
			this.kind = (uint) production_kind.g_deconstruction_element_set_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_deconstruction_element_set = p_deconstruction_element_set;
			children [1] = m_comma = p_token;
			children [2] = m_deconstruction_element = p_deconstruction_element;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule deconstruction-element-set
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_deconstruction_element != null) && node.m_deconstruction_element.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule deconstruction-element-set

		//
		// emit production tree node associated with any production of syntax rule deconstruction-element-set
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_deconstruction_element_set_1:
						// emit syntax tree node associated with production
						// deconstruction-element-set: deconstruction-element

						s += " " + node.m_deconstruction_element.Emit (depth - 1);
						break;
					case production_kind.g_deconstruction_element_set_2:
						// emit syntax tree node associated with production
						// deconstruction-element-set: deconstruction-element-set ',' deconstruction-element Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_deconstruction_element.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule deconstruction-element-set
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "deconstruction_element_set (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_deconstruction_element_set_1:
						// emit syntax tree node associated with production
						// deconstruction-element-set: deconstruction-element

						str += node.m_deconstruction_element.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_deconstruction_element_set_2:
						// emit syntax tree node associated with production
						// deconstruction-element-set: deconstruction-element-set ',' deconstruction-element Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_deconstruction_element.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule deconstruction-element-set

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-element-set with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					deconstruction_element_set.production_kind kind = (deconstruction_element_set.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case deconstruction_element_set.production_kind.g_deconstruction_element_set_1:
							// traverse syntax tree node associated with production
							// deconstruction-element-set: deconstruction-element

							node.m_deconstruction_element.Visit (visitor, appData);
							break;
						case deconstruction_element_set.production_kind.g_deconstruction_element_set_2:
							// traverse syntax tree node associated with production
							// deconstruction-element-set: deconstruction-element-set ',' deconstruction-element Left

							node.m_comma.Visit (visitor, appData);
							node.m_deconstruction_element.Visit (visitor, appData);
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
			for (deconstruction_element_set node = this; node != null; node = node.m_deconstruction_element_set)
			{
				node.parent = parent;
				node.m_deconstruction_element?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule deconstruction-element-set
		//

		public void _init ()
		{
			m_deconstruction_element = null;
			m_deconstruction_element_set = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (deconstruction_element_set p_deconstruction_element_set, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<deconstruction_element_set> stack = new Stack<deconstruction_element_set> ();
			deconstruction_element_set p_deconstruction_element_set;
			for (p_deconstruction_element_set = this; p_deconstruction_element_set != null; p_deconstruction_element_set = p_deconstruction_element_set.m_deconstruction_element_set)
				stack.Push (p_deconstruction_element_set);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule deconstruction-element-set

		// counter of all nodes associated with syntax rule deconstruction-element-set
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule deconstruction-element-set
		[DataMember (Name = "m_deconstruction_element")] public deconstruction_element m_deconstruction_element { get; private set; }
		[DataMember (Name = "m_deconstruction_element_set")] public deconstruction_element_set m_deconstruction_element_set { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule deconstruction-element-set

		// delegate function (callback) prototype associated with syntax rule deconstruction-element-set
		public delegate bool deconstruction_element_set_Callback (SyntaxTreeCallbackReason reason, deconstruction_element_set.production_kind kind, deconstruction_element_set p_deconstruction_element_set);

		// event associated with syntax rule deconstruction-element-set
		public event deconstruction_element_set_Callback deconstruction_element_set_Event;

		// event trigger associated with syntax rule deconstruction-element-set
		public bool Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason reason, deconstruction_element_set.production_kind kind, deconstruction_element_set p_deconstruction_element_set)
		{
			bool? status = deconstruction_element_set_Event?.Invoke (reason, kind, p_deconstruction_element_set);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule deconstruction-element-set
		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-element-set
		//

		public void Traverse (deconstruction_element_set p_deconstruction_element_set)
		{
			if (p_deconstruction_element_set.isLocked())
				return;
			if (Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (deconstruction_element_set.production_kind) p_deconstruction_element_set.kind, p_deconstruction_element_set))
				p_deconstruction_element_set.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					deconstruction_element_set.production_kind kind = (deconstruction_element_set.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case deconstruction_element_set.production_kind.g_deconstruction_element_set_1:
								// traverse syntax tree node associated with production
								// deconstruction-element-set: deconstruction-element

								if (Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_deconstruction_element);
								node.turn_inc ();
								Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case deconstruction_element_set.production_kind.g_deconstruction_element_set_2:
								// traverse syntax tree node associated with production
								// deconstruction-element-set: deconstruction-element-set ',' deconstruction-element Left

								if (Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_deconstruction_element);
								node.turn_inc ();
								Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (deconstruction_element_set.production_kind) p_deconstruction_element_set.kind, p_deconstruction_element_set);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-element-set
		//

		public void TraverseCommon (deconstruction_element_set p_deconstruction_element_set)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_deconstruction_element_set.kind, p_deconstruction_element_set))
				p_deconstruction_element_set.Iterate (null, (node, appData) =>
				{
					deconstruction_element_set.production_kind kind = (deconstruction_element_set.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case deconstruction_element_set.production_kind.g_deconstruction_element_set_1:
							// traverse syntax tree node associated with production
							// deconstruction-element-set: deconstruction-element

							TraverseCommon (node.m_deconstruction_element);
							break;
						case deconstruction_element_set.production_kind.g_deconstruction_element_set_2:
							// traverse syntax tree node associated with production
							// deconstruction-element-set: deconstruction-element-set ',' deconstruction-element Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_deconstruction_element);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_deconstruction_element_set.kind, p_deconstruction_element_set);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule deconstruction-element-set

		//
		// create syntax tree node associated with production
		// deconstruction-element-set: deconstruction-element

		//

		public deconstruction_element_set deconstruction_element_set_1 (deconstruction_element p_deconstruction_element)
		{
			deconstruction_element_set p_deconstruction_element_set_ref = new deconstruction_element_set(p_deconstruction_element);
			p_deconstruction_element.parent = p_deconstruction_element_set_ref;
			Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, deconstruction_element_set.production_kind.g_deconstruction_element_set_1, p_deconstruction_element_set_ref);
			return p_deconstruction_element_set_ref;
		}

		//
		// create syntax tree node associated with production
		// deconstruction-element-set: deconstruction-element-set ',' deconstruction-element Left

		//

		public deconstruction_element_set deconstruction_element_set_2 (deconstruction_element_set p_deconstruction_element_set, SyntaxTreeToken p_token, deconstruction_element p_deconstruction_element)
		{
			deconstruction_element_set p_deconstruction_element_set_ref = new deconstruction_element_set(p_deconstruction_element_set, p_token, p_deconstruction_element);
			p_deconstruction_element_set.parent = p_deconstruction_element_set_ref;
			p_token.parent = p_deconstruction_element_set_ref;
			p_deconstruction_element.parent = p_deconstruction_element_set_ref;
			Raise_deconstruction_element_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, deconstruction_element_set.production_kind.g_deconstruction_element_set_2, p_deconstruction_element_set_ref);
			return p_deconstruction_element_set_ref;
		}
		#endregion
	};
}
