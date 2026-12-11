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
	// class associated with syntax rule variable-initializer-list
	//

	[DataContract]
	public class	variable_initializer_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variable-initializer-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variable-initializer-list
		{
			g_variable_initializer_list_1 = 1,	// variable-initializer

			g_variable_initializer_list_2 = 2,	// variable-initializer-list ',' variable-initializer Left

		};
		#endregion
		#region production markers associated with the syntax rule variable-initializer-list

		// markers associated with production: variable-initializer-list -> variable-initializer

		public enum production_marker_1 : ushort
		{
			m_variable_initializer,
			final
		};

		// markers associated with production: variable-initializer-list -> variable-initializer-list ',' variable-initializer Left

		public enum production_marker_2 : ushort
		{
			m_variable_initializer_list,
			m_variable_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variable-initializer-list

		// Constructor declaration(s) associated with production(s) of syntax rule variable-initializer-list

		//
		// Constructor associated with the following production(s)
		// variable-initializer-list -> variable-initializer

		//

		public variable_initializer_list (variable_initializer p_variable_initializer) : base ((uint) ProductionID._variable_initializer_list_ID, (uint) production_kind.g_variable_initializer_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_variable_initializer = p_variable_initializer;
		}

		//
		// Constructor associated with the following production(s)
		// variable-initializer-list -> variable-initializer-list ',' variable-initializer Left

		//

		public variable_initializer_list (variable_initializer_list p_variable_initializer_list, SyntaxTreeToken p_token, variable_initializer p_variable_initializer) : base ((uint) ProductionID._variable_initializer_list_ID, (uint) production_kind.g_variable_initializer_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_variable_initializer_list = p_variable_initializer_list;
			children[1] = m_comma = p_token;
			children[2] = m_variable_initializer = p_variable_initializer;
		}

		public variable_initializer_list () { }

		// Copy constructor

		public variable_initializer_list (variable_initializer_list p_variable_initializer_list) : base (p_variable_initializer_list.id, p_variable_initializer_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variable_initializer_list.appInfo;
			switch ((production_kind) p_variable_initializer_list.kind)
			{
				case production_kind.g_variable_initializer_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_variable_initializer = (p_variable_initializer_list.m_variable_initializer != null) ? new variable_initializer (p_variable_initializer_list.m_variable_initializer) : null) != null) m_variable_initializer.parent = this;
					break;
				case production_kind.g_variable_initializer_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_variable_initializer_list = (p_variable_initializer_list.m_variable_initializer_list != null) ? new variable_initializer_list (p_variable_initializer_list.m_variable_initializer_list) : null) != null) m_variable_initializer_list.parent = this;
					if ((children [1] = m_comma = (p_variable_initializer_list.m_comma != null) ? new SyntaxTreeToken (p_variable_initializer_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_variable_initializer = (p_variable_initializer_list.m_variable_initializer != null) ? new variable_initializer (p_variable_initializer_list.m_variable_initializer) : null) != null) m_variable_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variable_initializer_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variable_initializer_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_variable_initializer?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variable-initializer-list

		// Content changing function(s) associated with production(s) of syntax rule variable-initializer-list

		//
		// Content changing function associated with following production(s)
		// variable-initializer-list -> variable-initializer

		//

		public void change(variable_initializer p_variable_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_initializer_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_variable_initializer = p_variable_initializer;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// variable-initializer-list -> variable-initializer-list ',' variable-initializer Left

		//

		public void change(variable_initializer_list p_variable_initializer_list, SyntaxTreeToken p_token, variable_initializer p_variable_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_initializer_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_variable_initializer_list = p_variable_initializer_list;
			children [1] = m_comma = p_token;
			children [2] = m_variable_initializer = p_variable_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variable-initializer-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_variable_initializer != null) && node.m_variable_initializer.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variable-initializer-list

		//
		// emit production tree node associated with any production of syntax rule variable-initializer-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_variable_initializer_list_1:
						// emit syntax tree node associated with production
						// variable-initializer-list: variable-initializer

						s += " " + node.m_variable_initializer.Emit (depth - 1);
						break;
					case production_kind.g_variable_initializer_list_2:
						// emit syntax tree node associated with production
						// variable-initializer-list: variable-initializer-list ',' variable-initializer Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_variable_initializer.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variable-initializer-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "variable_initializer_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_variable_initializer_list_1:
						// emit syntax tree node associated with production
						// variable-initializer-list: variable-initializer

						str += node.m_variable_initializer.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_variable_initializer_list_2:
						// emit syntax tree node associated with production
						// variable-initializer-list: variable-initializer-list ',' variable-initializer Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_variable_initializer.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variable-initializer-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variable-initializer-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					variable_initializer_list.production_kind kind = (variable_initializer_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case variable_initializer_list.production_kind.g_variable_initializer_list_1:
							// traverse syntax tree node associated with production
							// variable-initializer-list: variable-initializer

							node.m_variable_initializer.Visit (visitor, appData);
							break;
						case variable_initializer_list.production_kind.g_variable_initializer_list_2:
							// traverse syntax tree node associated with production
							// variable-initializer-list: variable-initializer-list ',' variable-initializer Left

							node.m_comma.Visit (visitor, appData);
							node.m_variable_initializer.Visit (visitor, appData);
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
			for (variable_initializer_list node = this; node != null; node = node.m_variable_initializer_list)
			{
				node.parent = parent;
				node.m_variable_initializer?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule variable-initializer-list
		//

		public void _init ()
		{
			m_variable_initializer = null;
			m_variable_initializer_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (variable_initializer_list p_variable_initializer_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<variable_initializer_list> stack = new Stack<variable_initializer_list> ();
			variable_initializer_list p_variable_initializer_list;
			for (p_variable_initializer_list = this; p_variable_initializer_list != null; p_variable_initializer_list = p_variable_initializer_list.m_variable_initializer_list)
				stack.Push (p_variable_initializer_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variable-initializer-list

		// counter of all nodes associated with syntax rule variable-initializer-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variable-initializer-list
		[DataMember (Name = "m_variable_initializer")] public variable_initializer m_variable_initializer { get; private set; }
		[DataMember (Name = "m_variable_initializer_list")] public variable_initializer_list m_variable_initializer_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variable-initializer-list

		// delegate function (callback) prototype associated with syntax rule variable-initializer-list
		public delegate bool variable_initializer_list_Callback (SyntaxTreeCallbackReason reason, variable_initializer_list.production_kind kind, variable_initializer_list p_variable_initializer_list);

		// event associated with syntax rule variable-initializer-list
		public event variable_initializer_list_Callback variable_initializer_list_Event;

		// event trigger associated with syntax rule variable-initializer-list
		public bool Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason reason, variable_initializer_list.production_kind kind, variable_initializer_list p_variable_initializer_list)
		{
			bool? status = variable_initializer_list_Event?.Invoke (reason, kind, p_variable_initializer_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variable-initializer-list
		//
		// traverse syntax tree node associated with any production of syntax rule variable-initializer-list
		//

		public void Traverse (variable_initializer_list p_variable_initializer_list)
		{
			if (p_variable_initializer_list.isLocked())
				return;
			if (Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (variable_initializer_list.production_kind) p_variable_initializer_list.kind, p_variable_initializer_list))
				p_variable_initializer_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					variable_initializer_list.production_kind kind = (variable_initializer_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case variable_initializer_list.production_kind.g_variable_initializer_list_1:
								// traverse syntax tree node associated with production
								// variable-initializer-list: variable-initializer

								if (Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_variable_initializer);
								node.turn_inc ();
								Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case variable_initializer_list.production_kind.g_variable_initializer_list_2:
								// traverse syntax tree node associated with production
								// variable-initializer-list: variable-initializer-list ',' variable-initializer Left

								if (Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_variable_initializer);
								node.turn_inc ();
								Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (variable_initializer_list.production_kind) p_variable_initializer_list.kind, p_variable_initializer_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variable-initializer-list
		//

		public void TraverseCommon (variable_initializer_list p_variable_initializer_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_variable_initializer_list.kind, p_variable_initializer_list))
				p_variable_initializer_list.Iterate (null, (node, appData) =>
				{
					variable_initializer_list.production_kind kind = (variable_initializer_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case variable_initializer_list.production_kind.g_variable_initializer_list_1:
							// traverse syntax tree node associated with production
							// variable-initializer-list: variable-initializer

							TraverseCommon (node.m_variable_initializer);
							break;
						case variable_initializer_list.production_kind.g_variable_initializer_list_2:
							// traverse syntax tree node associated with production
							// variable-initializer-list: variable-initializer-list ',' variable-initializer Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_variable_initializer);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_variable_initializer_list.kind, p_variable_initializer_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variable-initializer-list

		//
		// create syntax tree node associated with production
		// variable-initializer-list: variable-initializer

		//

		public variable_initializer_list variable_initializer_list_1 (variable_initializer p_variable_initializer)
		{
			variable_initializer_list p_variable_initializer_list_ref = new variable_initializer_list(p_variable_initializer);
			p_variable_initializer.parent = p_variable_initializer_list_ref;
			Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_initializer_list.production_kind.g_variable_initializer_list_1, p_variable_initializer_list_ref);
			return p_variable_initializer_list_ref;
		}

		//
		// create syntax tree node associated with production
		// variable-initializer-list: variable-initializer-list ',' variable-initializer Left

		//

		public variable_initializer_list variable_initializer_list_2 (variable_initializer_list p_variable_initializer_list, SyntaxTreeToken p_token, variable_initializer p_variable_initializer)
		{
			variable_initializer_list p_variable_initializer_list_ref = new variable_initializer_list(p_variable_initializer_list, p_token, p_variable_initializer);
			p_variable_initializer_list.parent = p_variable_initializer_list_ref;
			p_token.parent = p_variable_initializer_list_ref;
			p_variable_initializer.parent = p_variable_initializer_list_ref;
			Raise_variable_initializer_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_initializer_list.production_kind.g_variable_initializer_list_2, p_variable_initializer_list_ref);
			return p_variable_initializer_list_ref;
		}
		#endregion
	};
}
