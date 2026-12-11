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
	// class associated with syntax rule element-initializer-list
	//

	[DataContract]
	public class	element_initializer_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule element-initializer-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule element-initializer-list
		{
			g_element_initializer_list_1 = 1,	// element-initializer

			g_element_initializer_list_2 = 2,	// element-initializer-list ',' element-initializer Left

		};
		#endregion
		#region production markers associated with the syntax rule element-initializer-list

		// markers associated with production: element-initializer-list -> element-initializer

		public enum production_marker_1 : ushort
		{
			m_element_initializer,
			final
		};

		// markers associated with production: element-initializer-list -> element-initializer-list ',' element-initializer Left

		public enum production_marker_2 : ushort
		{
			m_element_initializer_list,
			m_element_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule element-initializer-list

		// Constructor declaration(s) associated with production(s) of syntax rule element-initializer-list

		//
		// Constructor associated with the following production(s)
		// element-initializer-list -> element-initializer

		//

		public element_initializer_list (element_initializer p_element_initializer) : base ((uint) ProductionID._element_initializer_list_ID, (uint) production_kind.g_element_initializer_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_element_initializer = p_element_initializer;
		}

		//
		// Constructor associated with the following production(s)
		// element-initializer-list -> element-initializer-list ',' element-initializer Left

		//

		public element_initializer_list (element_initializer_list p_element_initializer_list, SyntaxTreeToken p_token, element_initializer p_element_initializer) : base ((uint) ProductionID._element_initializer_list_ID, (uint) production_kind.g_element_initializer_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_element_initializer_list = p_element_initializer_list;
			children[1] = m_comma = p_token;
			children[2] = m_element_initializer = p_element_initializer;
		}

		public element_initializer_list () { }

		// Copy constructor

		public element_initializer_list (element_initializer_list p_element_initializer_list) : base (p_element_initializer_list.id, p_element_initializer_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_element_initializer_list.appInfo;
			switch ((production_kind) p_element_initializer_list.kind)
			{
				case production_kind.g_element_initializer_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_element_initializer = (p_element_initializer_list.m_element_initializer != null) ? new element_initializer (p_element_initializer_list.m_element_initializer) : null) != null) m_element_initializer.parent = this;
					break;
				case production_kind.g_element_initializer_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_element_initializer_list = (p_element_initializer_list.m_element_initializer_list != null) ? new element_initializer_list (p_element_initializer_list.m_element_initializer_list) : null) != null) m_element_initializer_list.parent = this;
					if ((children [1] = m_comma = (p_element_initializer_list.m_comma != null) ? new SyntaxTreeToken (p_element_initializer_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_element_initializer = (p_element_initializer_list.m_element_initializer != null) ? new element_initializer (p_element_initializer_list.m_element_initializer) : null) != null) m_element_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "element_initializer_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new element_initializer_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_element_initializer?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule element-initializer-list

		// Content changing function(s) associated with production(s) of syntax rule element-initializer-list

		//
		// Content changing function associated with following production(s)
		// element-initializer-list -> element-initializer

		//

		public void change(element_initializer p_element_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_element_initializer_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_element_initializer = p_element_initializer;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// element-initializer-list -> element-initializer-list ',' element-initializer Left

		//

		public void change(element_initializer_list p_element_initializer_list, SyntaxTreeToken p_token, element_initializer p_element_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_element_initializer_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_element_initializer_list = p_element_initializer_list;
			children [1] = m_comma = p_token;
			children [2] = m_element_initializer = p_element_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule element-initializer-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_element_initializer != null) && node.m_element_initializer.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule element-initializer-list

		//
		// emit production tree node associated with any production of syntax rule element-initializer-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_element_initializer_list_1:
						// emit syntax tree node associated with production
						// element-initializer-list: element-initializer

						s += " " + node.m_element_initializer.Emit (depth - 1);
						break;
					case production_kind.g_element_initializer_list_2:
						// emit syntax tree node associated with production
						// element-initializer-list: element-initializer-list ',' element-initializer Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_element_initializer.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule element-initializer-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "element_initializer_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_element_initializer_list_1:
						// emit syntax tree node associated with production
						// element-initializer-list: element-initializer

						str += node.m_element_initializer.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_element_initializer_list_2:
						// emit syntax tree node associated with production
						// element-initializer-list: element-initializer-list ',' element-initializer Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_element_initializer.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule element-initializer-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule element-initializer-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					element_initializer_list.production_kind kind = (element_initializer_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case element_initializer_list.production_kind.g_element_initializer_list_1:
							// traverse syntax tree node associated with production
							// element-initializer-list: element-initializer

							node.m_element_initializer.Visit (visitor, appData);
							break;
						case element_initializer_list.production_kind.g_element_initializer_list_2:
							// traverse syntax tree node associated with production
							// element-initializer-list: element-initializer-list ',' element-initializer Left

							node.m_comma.Visit (visitor, appData);
							node.m_element_initializer.Visit (visitor, appData);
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
			for (element_initializer_list node = this; node != null; node = node.m_element_initializer_list)
			{
				node.parent = parent;
				node.m_element_initializer?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule element-initializer-list
		//

		public void _init ()
		{
			m_element_initializer = null;
			m_element_initializer_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (element_initializer_list p_element_initializer_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<element_initializer_list> stack = new Stack<element_initializer_list> ();
			element_initializer_list p_element_initializer_list;
			for (p_element_initializer_list = this; p_element_initializer_list != null; p_element_initializer_list = p_element_initializer_list.m_element_initializer_list)
				stack.Push (p_element_initializer_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule element-initializer-list

		// counter of all nodes associated with syntax rule element-initializer-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule element-initializer-list
		[DataMember (Name = "m_element_initializer")] public element_initializer m_element_initializer { get; private set; }
		[DataMember (Name = "m_element_initializer_list")] public element_initializer_list m_element_initializer_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule element-initializer-list

		// delegate function (callback) prototype associated with syntax rule element-initializer-list
		public delegate bool element_initializer_list_Callback (SyntaxTreeCallbackReason reason, element_initializer_list.production_kind kind, element_initializer_list p_element_initializer_list);

		// event associated with syntax rule element-initializer-list
		public event element_initializer_list_Callback element_initializer_list_Event;

		// event trigger associated with syntax rule element-initializer-list
		public bool Raise_element_initializer_list_Event (SyntaxTreeCallbackReason reason, element_initializer_list.production_kind kind, element_initializer_list p_element_initializer_list)
		{
			bool? status = element_initializer_list_Event?.Invoke (reason, kind, p_element_initializer_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule element-initializer-list
		//
		// traverse syntax tree node associated with any production of syntax rule element-initializer-list
		//

		public void Traverse (element_initializer_list p_element_initializer_list)
		{
			if (p_element_initializer_list.isLocked())
				return;
			if (Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (element_initializer_list.production_kind) p_element_initializer_list.kind, p_element_initializer_list))
				p_element_initializer_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					element_initializer_list.production_kind kind = (element_initializer_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case element_initializer_list.production_kind.g_element_initializer_list_1:
								// traverse syntax tree node associated with production
								// element-initializer-list: element-initializer

								if (Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_element_initializer);
								node.turn_inc ();
								Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case element_initializer_list.production_kind.g_element_initializer_list_2:
								// traverse syntax tree node associated with production
								// element-initializer-list: element-initializer-list ',' element-initializer Left

								if (Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_element_initializer);
								node.turn_inc ();
								Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (element_initializer_list.production_kind) p_element_initializer_list.kind, p_element_initializer_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule element-initializer-list
		//

		public void TraverseCommon (element_initializer_list p_element_initializer_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_element_initializer_list.kind, p_element_initializer_list))
				p_element_initializer_list.Iterate (null, (node, appData) =>
				{
					element_initializer_list.production_kind kind = (element_initializer_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case element_initializer_list.production_kind.g_element_initializer_list_1:
							// traverse syntax tree node associated with production
							// element-initializer-list: element-initializer

							TraverseCommon (node.m_element_initializer);
							break;
						case element_initializer_list.production_kind.g_element_initializer_list_2:
							// traverse syntax tree node associated with production
							// element-initializer-list: element-initializer-list ',' element-initializer Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_element_initializer);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_element_initializer_list.kind, p_element_initializer_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule element-initializer-list

		//
		// create syntax tree node associated with production
		// element-initializer-list: element-initializer

		//

		public element_initializer_list element_initializer_list_1 (element_initializer p_element_initializer)
		{
			element_initializer_list p_element_initializer_list_ref = new element_initializer_list(p_element_initializer);
			p_element_initializer.parent = p_element_initializer_list_ref;
			Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, element_initializer_list.production_kind.g_element_initializer_list_1, p_element_initializer_list_ref);
			return p_element_initializer_list_ref;
		}

		//
		// create syntax tree node associated with production
		// element-initializer-list: element-initializer-list ',' element-initializer Left

		//

		public element_initializer_list element_initializer_list_2 (element_initializer_list p_element_initializer_list, SyntaxTreeToken p_token, element_initializer p_element_initializer)
		{
			element_initializer_list p_element_initializer_list_ref = new element_initializer_list(p_element_initializer_list, p_token, p_element_initializer);
			p_element_initializer_list.parent = p_element_initializer_list_ref;
			p_token.parent = p_element_initializer_list_ref;
			p_element_initializer.parent = p_element_initializer_list_ref;
			Raise_element_initializer_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, element_initializer_list.production_kind.g_element_initializer_list_2, p_element_initializer_list_ref);
			return p_element_initializer_list_ref;
		}
		#endregion
	};
}
