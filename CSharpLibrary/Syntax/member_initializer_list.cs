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
	// class associated with syntax rule member-initializer-list
	//

	[DataContract]
	public class	member_initializer_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule member-initializer-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule member-initializer-list
		{
			g_member_initializer_list_1 = 1,	// member-initializer

			g_member_initializer_list_2 = 2,	// member-initializer-list ',' member-initializer Left

		};
		#endregion
		#region production markers associated with the syntax rule member-initializer-list

		// markers associated with production: member-initializer-list -> member-initializer

		public enum production_marker_1 : ushort
		{
			m_member_initializer,
			final
		};

		// markers associated with production: member-initializer-list -> member-initializer-list ',' member-initializer Left

		public enum production_marker_2 : ushort
		{
			m_member_initializer_list,
			m_member_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule member-initializer-list

		// Constructor declaration(s) associated with production(s) of syntax rule member-initializer-list

		//
		// Constructor associated with the following production(s)
		// member-initializer-list -> member-initializer

		//

		public member_initializer_list (member_initializer p_member_initializer) : base ((uint) ProductionID._member_initializer_list_ID, (uint) production_kind.g_member_initializer_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_member_initializer = p_member_initializer;
		}

		//
		// Constructor associated with the following production(s)
		// member-initializer-list -> member-initializer-list ',' member-initializer Left

		//

		public member_initializer_list (member_initializer_list p_member_initializer_list, SyntaxTreeToken p_token, member_initializer p_member_initializer) : base ((uint) ProductionID._member_initializer_list_ID, (uint) production_kind.g_member_initializer_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_member_initializer_list = p_member_initializer_list;
			children[1] = m_comma = p_token;
			children[2] = m_member_initializer = p_member_initializer;
		}

		public member_initializer_list () { }

		// Copy constructor

		public member_initializer_list (member_initializer_list p_member_initializer_list) : base (p_member_initializer_list.id, p_member_initializer_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_member_initializer_list.appInfo;
			switch ((production_kind) p_member_initializer_list.kind)
			{
				case production_kind.g_member_initializer_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_member_initializer = (p_member_initializer_list.m_member_initializer != null) ? new member_initializer (p_member_initializer_list.m_member_initializer) : null) != null) m_member_initializer.parent = this;
					break;
				case production_kind.g_member_initializer_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_member_initializer_list = (p_member_initializer_list.m_member_initializer_list != null) ? new member_initializer_list (p_member_initializer_list.m_member_initializer_list) : null) != null) m_member_initializer_list.parent = this;
					if ((children [1] = m_comma = (p_member_initializer_list.m_comma != null) ? new SyntaxTreeToken (p_member_initializer_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_member_initializer = (p_member_initializer_list.m_member_initializer != null) ? new member_initializer (p_member_initializer_list.m_member_initializer) : null) != null) m_member_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "member_initializer_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new member_initializer_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_member_initializer?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule member-initializer-list

		// Content changing function(s) associated with production(s) of syntax rule member-initializer-list

		//
		// Content changing function associated with following production(s)
		// member-initializer-list -> member-initializer

		//

		public void change(member_initializer p_member_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_initializer_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_member_initializer = p_member_initializer;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// member-initializer-list -> member-initializer-list ',' member-initializer Left

		//

		public void change(member_initializer_list p_member_initializer_list, SyntaxTreeToken p_token, member_initializer p_member_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_initializer_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_member_initializer_list = p_member_initializer_list;
			children [1] = m_comma = p_token;
			children [2] = m_member_initializer = p_member_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule member-initializer-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_member_initializer != null) && node.m_member_initializer.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule member-initializer-list

		//
		// emit production tree node associated with any production of syntax rule member-initializer-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_member_initializer_list_1:
						// emit syntax tree node associated with production
						// member-initializer-list: member-initializer

						s += " " + node.m_member_initializer.Emit (depth - 1);
						break;
					case production_kind.g_member_initializer_list_2:
						// emit syntax tree node associated with production
						// member-initializer-list: member-initializer-list ',' member-initializer Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_member_initializer.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule member-initializer-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "member_initializer_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_member_initializer_list_1:
						// emit syntax tree node associated with production
						// member-initializer-list: member-initializer

						str += node.m_member_initializer.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_member_initializer_list_2:
						// emit syntax tree node associated with production
						// member-initializer-list: member-initializer-list ',' member-initializer Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_member_initializer.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule member-initializer-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule member-initializer-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					member_initializer_list.production_kind kind = (member_initializer_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case member_initializer_list.production_kind.g_member_initializer_list_1:
							// traverse syntax tree node associated with production
							// member-initializer-list: member-initializer

							node.m_member_initializer.Visit (visitor, appData);
							break;
						case member_initializer_list.production_kind.g_member_initializer_list_2:
							// traverse syntax tree node associated with production
							// member-initializer-list: member-initializer-list ',' member-initializer Left

							node.m_comma.Visit (visitor, appData);
							node.m_member_initializer.Visit (visitor, appData);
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
			for (member_initializer_list node = this; node != null; node = node.m_member_initializer_list)
			{
				node.parent = parent;
				node.m_member_initializer?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule member-initializer-list
		//

		public void _init ()
		{
			m_member_initializer = null;
			m_member_initializer_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (member_initializer_list p_member_initializer_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<member_initializer_list> stack = new Stack<member_initializer_list> ();
			member_initializer_list p_member_initializer_list;
			for (p_member_initializer_list = this; p_member_initializer_list != null; p_member_initializer_list = p_member_initializer_list.m_member_initializer_list)
				stack.Push (p_member_initializer_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule member-initializer-list

		// counter of all nodes associated with syntax rule member-initializer-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule member-initializer-list
		[DataMember (Name = "m_member_initializer")] public member_initializer m_member_initializer { get; private set; }
		[DataMember (Name = "m_member_initializer_list")] public member_initializer_list m_member_initializer_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule member-initializer-list

		// delegate function (callback) prototype associated with syntax rule member-initializer-list
		public delegate bool member_initializer_list_Callback (SyntaxTreeCallbackReason reason, member_initializer_list.production_kind kind, member_initializer_list p_member_initializer_list);

		// event associated with syntax rule member-initializer-list
		public event member_initializer_list_Callback member_initializer_list_Event;

		// event trigger associated with syntax rule member-initializer-list
		public bool Raise_member_initializer_list_Event (SyntaxTreeCallbackReason reason, member_initializer_list.production_kind kind, member_initializer_list p_member_initializer_list)
		{
			bool? status = member_initializer_list_Event?.Invoke (reason, kind, p_member_initializer_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule member-initializer-list
		//
		// traverse syntax tree node associated with any production of syntax rule member-initializer-list
		//

		public void Traverse (member_initializer_list p_member_initializer_list)
		{
			if (p_member_initializer_list.isLocked())
				return;
			if (Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (member_initializer_list.production_kind) p_member_initializer_list.kind, p_member_initializer_list))
				p_member_initializer_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					member_initializer_list.production_kind kind = (member_initializer_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case member_initializer_list.production_kind.g_member_initializer_list_1:
								// traverse syntax tree node associated with production
								// member-initializer-list: member-initializer

								if (Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_member_initializer);
								node.turn_inc ();
								Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case member_initializer_list.production_kind.g_member_initializer_list_2:
								// traverse syntax tree node associated with production
								// member-initializer-list: member-initializer-list ',' member-initializer Left

								if (Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_member_initializer);
								node.turn_inc ();
								Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (member_initializer_list.production_kind) p_member_initializer_list.kind, p_member_initializer_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule member-initializer-list
		//

		public void TraverseCommon (member_initializer_list p_member_initializer_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_member_initializer_list.kind, p_member_initializer_list))
				p_member_initializer_list.Iterate (null, (node, appData) =>
				{
					member_initializer_list.production_kind kind = (member_initializer_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case member_initializer_list.production_kind.g_member_initializer_list_1:
							// traverse syntax tree node associated with production
							// member-initializer-list: member-initializer

							TraverseCommon (node.m_member_initializer);
							break;
						case member_initializer_list.production_kind.g_member_initializer_list_2:
							// traverse syntax tree node associated with production
							// member-initializer-list: member-initializer-list ',' member-initializer Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_member_initializer);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_member_initializer_list.kind, p_member_initializer_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule member-initializer-list

		//
		// create syntax tree node associated with production
		// member-initializer-list: member-initializer

		//

		public member_initializer_list member_initializer_list_1 (member_initializer p_member_initializer)
		{
			member_initializer_list p_member_initializer_list_ref = new member_initializer_list(p_member_initializer);
			p_member_initializer.parent = p_member_initializer_list_ref;
			Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_initializer_list.production_kind.g_member_initializer_list_1, p_member_initializer_list_ref);
			return p_member_initializer_list_ref;
		}

		//
		// create syntax tree node associated with production
		// member-initializer-list: member-initializer-list ',' member-initializer Left

		//

		public member_initializer_list member_initializer_list_2 (member_initializer_list p_member_initializer_list, SyntaxTreeToken p_token, member_initializer p_member_initializer)
		{
			member_initializer_list p_member_initializer_list_ref = new member_initializer_list(p_member_initializer_list, p_token, p_member_initializer);
			p_member_initializer_list.parent = p_member_initializer_list_ref;
			p_token.parent = p_member_initializer_list_ref;
			p_member_initializer.parent = p_member_initializer_list_ref;
			Raise_member_initializer_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_initializer_list.production_kind.g_member_initializer_list_2, p_member_initializer_list_ref);
			return p_member_initializer_list_ref;
		}
		#endregion
	};
}
