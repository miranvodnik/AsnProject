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
	// class associated with syntax rule explicit-anonymous-function-parameter-list
	//

	[DataContract]
	public class	explicit_anonymous_function_parameter_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule explicit-anonymous-function-parameter-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule explicit-anonymous-function-parameter-list
		{
			g_explicit_anonymous_function_parameter_list_1 = 1,	// explicit-anonymous-function-parameter

			g_explicit_anonymous_function_parameter_list_2 = 2,	// explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

		};
		#endregion
		#region production markers associated with the syntax rule explicit-anonymous-function-parameter-list

		// markers associated with production: explicit-anonymous-function-parameter-list -> explicit-anonymous-function-parameter

		public enum production_marker_1 : ushort
		{
			m_explicit_anonymous_function_parameter,
			final
		};

		// markers associated with production: explicit-anonymous-function-parameter-list -> explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

		public enum production_marker_2 : ushort
		{
			m_explicit_anonymous_function_parameter_list,
			m_explicit_anonymous_function_parameter,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule explicit-anonymous-function-parameter-list

		// Constructor declaration(s) associated with production(s) of syntax rule explicit-anonymous-function-parameter-list

		//
		// Constructor associated with the following production(s)
		// explicit-anonymous-function-parameter-list -> explicit-anonymous-function-parameter

		//

		public explicit_anonymous_function_parameter_list (explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter) : base ((uint) ProductionID._explicit_anonymous_function_parameter_list_ID, (uint) production_kind.g_explicit_anonymous_function_parameter_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_explicit_anonymous_function_parameter = p_explicit_anonymous_function_parameter;
		}

		//
		// Constructor associated with the following production(s)
		// explicit-anonymous-function-parameter-list -> explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

		//

		public explicit_anonymous_function_parameter_list (explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list, SyntaxTreeToken p_token, explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter) : base ((uint) ProductionID._explicit_anonymous_function_parameter_list_ID, (uint) production_kind.g_explicit_anonymous_function_parameter_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_explicit_anonymous_function_parameter_list = p_explicit_anonymous_function_parameter_list;
			children[1] = m_comma = p_token;
			children[2] = m_explicit_anonymous_function_parameter = p_explicit_anonymous_function_parameter;
		}

		public explicit_anonymous_function_parameter_list () { }

		// Copy constructor

		public explicit_anonymous_function_parameter_list (explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list) : base (p_explicit_anonymous_function_parameter_list.id, p_explicit_anonymous_function_parameter_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_explicit_anonymous_function_parameter_list.appInfo;
			switch ((production_kind) p_explicit_anonymous_function_parameter_list.kind)
			{
				case production_kind.g_explicit_anonymous_function_parameter_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_explicit_anonymous_function_parameter = (p_explicit_anonymous_function_parameter_list.m_explicit_anonymous_function_parameter != null) ? new explicit_anonymous_function_parameter (p_explicit_anonymous_function_parameter_list.m_explicit_anonymous_function_parameter) : null) != null) m_explicit_anonymous_function_parameter.parent = this;
					break;
				case production_kind.g_explicit_anonymous_function_parameter_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_explicit_anonymous_function_parameter_list = (p_explicit_anonymous_function_parameter_list.m_explicit_anonymous_function_parameter_list != null) ? new explicit_anonymous_function_parameter_list (p_explicit_anonymous_function_parameter_list.m_explicit_anonymous_function_parameter_list) : null) != null) m_explicit_anonymous_function_parameter_list.parent = this;
					if ((children [1] = m_comma = (p_explicit_anonymous_function_parameter_list.m_comma != null) ? new SyntaxTreeToken (p_explicit_anonymous_function_parameter_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_explicit_anonymous_function_parameter = (p_explicit_anonymous_function_parameter_list.m_explicit_anonymous_function_parameter != null) ? new explicit_anonymous_function_parameter (p_explicit_anonymous_function_parameter_list.m_explicit_anonymous_function_parameter) : null) != null) m_explicit_anonymous_function_parameter.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "explicit_anonymous_function_parameter_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new explicit_anonymous_function_parameter_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_explicit_anonymous_function_parameter?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule explicit-anonymous-function-parameter-list

		// Content changing function(s) associated with production(s) of syntax rule explicit-anonymous-function-parameter-list

		//
		// Content changing function associated with following production(s)
		// explicit-anonymous-function-parameter-list -> explicit-anonymous-function-parameter

		//

		public void change(explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_explicit_anonymous_function_parameter_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_explicit_anonymous_function_parameter = p_explicit_anonymous_function_parameter;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// explicit-anonymous-function-parameter-list -> explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

		//

		public void change(explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list, SyntaxTreeToken p_token, explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_explicit_anonymous_function_parameter_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_explicit_anonymous_function_parameter_list = p_explicit_anonymous_function_parameter_list;
			children [1] = m_comma = p_token;
			children [2] = m_explicit_anonymous_function_parameter = p_explicit_anonymous_function_parameter;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule explicit-anonymous-function-parameter-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_explicit_anonymous_function_parameter != null) && node.m_explicit_anonymous_function_parameter.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule explicit-anonymous-function-parameter-list

		//
		// emit production tree node associated with any production of syntax rule explicit-anonymous-function-parameter-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_explicit_anonymous_function_parameter_list_1:
						// emit syntax tree node associated with production
						// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter

						s += " " + node.m_explicit_anonymous_function_parameter.Emit (depth - 1);
						break;
					case production_kind.g_explicit_anonymous_function_parameter_list_2:
						// emit syntax tree node associated with production
						// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_explicit_anonymous_function_parameter.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule explicit-anonymous-function-parameter-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "explicit_anonymous_function_parameter_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_explicit_anonymous_function_parameter_list_1:
						// emit syntax tree node associated with production
						// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter

						str += node.m_explicit_anonymous_function_parameter.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_explicit_anonymous_function_parameter_list_2:
						// emit syntax tree node associated with production
						// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_explicit_anonymous_function_parameter.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule explicit-anonymous-function-parameter-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule explicit-anonymous-function-parameter-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					explicit_anonymous_function_parameter_list.production_kind kind = (explicit_anonymous_function_parameter_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case explicit_anonymous_function_parameter_list.production_kind.g_explicit_anonymous_function_parameter_list_1:
							// traverse syntax tree node associated with production
							// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter

							node.m_explicit_anonymous_function_parameter.Visit (visitor, appData);
							break;
						case explicit_anonymous_function_parameter_list.production_kind.g_explicit_anonymous_function_parameter_list_2:
							// traverse syntax tree node associated with production
							// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

							node.m_comma.Visit (visitor, appData);
							node.m_explicit_anonymous_function_parameter.Visit (visitor, appData);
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
			for (explicit_anonymous_function_parameter_list node = this; node != null; node = node.m_explicit_anonymous_function_parameter_list)
			{
				node.parent = parent;
				node.m_explicit_anonymous_function_parameter?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule explicit-anonymous-function-parameter-list
		//

		public void _init ()
		{
			m_explicit_anonymous_function_parameter = null;
			m_explicit_anonymous_function_parameter_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<explicit_anonymous_function_parameter_list> stack = new Stack<explicit_anonymous_function_parameter_list> ();
			explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list;
			for (p_explicit_anonymous_function_parameter_list = this; p_explicit_anonymous_function_parameter_list != null; p_explicit_anonymous_function_parameter_list = p_explicit_anonymous_function_parameter_list.m_explicit_anonymous_function_parameter_list)
				stack.Push (p_explicit_anonymous_function_parameter_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule explicit-anonymous-function-parameter-list

		// counter of all nodes associated with syntax rule explicit-anonymous-function-parameter-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule explicit-anonymous-function-parameter-list
		[DataMember (Name = "m_explicit_anonymous_function_parameter")] public explicit_anonymous_function_parameter m_explicit_anonymous_function_parameter { get; private set; }
		[DataMember (Name = "m_explicit_anonymous_function_parameter_list")] public explicit_anonymous_function_parameter_list m_explicit_anonymous_function_parameter_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule explicit-anonymous-function-parameter-list

		// delegate function (callback) prototype associated with syntax rule explicit-anonymous-function-parameter-list
		public delegate bool explicit_anonymous_function_parameter_list_Callback (SyntaxTreeCallbackReason reason, explicit_anonymous_function_parameter_list.production_kind kind, explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list);

		// event associated with syntax rule explicit-anonymous-function-parameter-list
		public event explicit_anonymous_function_parameter_list_Callback explicit_anonymous_function_parameter_list_Event;

		// event trigger associated with syntax rule explicit-anonymous-function-parameter-list
		public bool Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason reason, explicit_anonymous_function_parameter_list.production_kind kind, explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list)
		{
			bool? status = explicit_anonymous_function_parameter_list_Event?.Invoke (reason, kind, p_explicit_anonymous_function_parameter_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule explicit-anonymous-function-parameter-list
		//
		// traverse syntax tree node associated with any production of syntax rule explicit-anonymous-function-parameter-list
		//

		public void Traverse (explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list)
		{
			if (p_explicit_anonymous_function_parameter_list.isLocked())
				return;
			if (Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (explicit_anonymous_function_parameter_list.production_kind) p_explicit_anonymous_function_parameter_list.kind, p_explicit_anonymous_function_parameter_list))
				p_explicit_anonymous_function_parameter_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					explicit_anonymous_function_parameter_list.production_kind kind = (explicit_anonymous_function_parameter_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case explicit_anonymous_function_parameter_list.production_kind.g_explicit_anonymous_function_parameter_list_1:
								// traverse syntax tree node associated with production
								// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter

								if (Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_explicit_anonymous_function_parameter);
								node.turn_inc ();
								Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case explicit_anonymous_function_parameter_list.production_kind.g_explicit_anonymous_function_parameter_list_2:
								// traverse syntax tree node associated with production
								// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

								if (Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_explicit_anonymous_function_parameter);
								node.turn_inc ();
								Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (explicit_anonymous_function_parameter_list.production_kind) p_explicit_anonymous_function_parameter_list.kind, p_explicit_anonymous_function_parameter_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule explicit-anonymous-function-parameter-list
		//

		public void TraverseCommon (explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_explicit_anonymous_function_parameter_list.kind, p_explicit_anonymous_function_parameter_list))
				p_explicit_anonymous_function_parameter_list.Iterate (null, (node, appData) =>
				{
					explicit_anonymous_function_parameter_list.production_kind kind = (explicit_anonymous_function_parameter_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case explicit_anonymous_function_parameter_list.production_kind.g_explicit_anonymous_function_parameter_list_1:
							// traverse syntax tree node associated with production
							// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter

							TraverseCommon (node.m_explicit_anonymous_function_parameter);
							break;
						case explicit_anonymous_function_parameter_list.production_kind.g_explicit_anonymous_function_parameter_list_2:
							// traverse syntax tree node associated with production
							// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_explicit_anonymous_function_parameter);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_explicit_anonymous_function_parameter_list.kind, p_explicit_anonymous_function_parameter_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule explicit-anonymous-function-parameter-list

		//
		// create syntax tree node associated with production
		// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter

		//

		public explicit_anonymous_function_parameter_list explicit_anonymous_function_parameter_list_1 (explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter)
		{
			explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list_ref = new explicit_anonymous_function_parameter_list(p_explicit_anonymous_function_parameter);
			p_explicit_anonymous_function_parameter.parent = p_explicit_anonymous_function_parameter_list_ref;
			Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, explicit_anonymous_function_parameter_list.production_kind.g_explicit_anonymous_function_parameter_list_1, p_explicit_anonymous_function_parameter_list_ref);
			return p_explicit_anonymous_function_parameter_list_ref;
		}

		//
		// create syntax tree node associated with production
		// explicit-anonymous-function-parameter-list: explicit-anonymous-function-parameter-list ',' explicit-anonymous-function-parameter Left

		//

		public explicit_anonymous_function_parameter_list explicit_anonymous_function_parameter_list_2 (explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list, SyntaxTreeToken p_token, explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter)
		{
			explicit_anonymous_function_parameter_list p_explicit_anonymous_function_parameter_list_ref = new explicit_anonymous_function_parameter_list(p_explicit_anonymous_function_parameter_list, p_token, p_explicit_anonymous_function_parameter);
			p_explicit_anonymous_function_parameter_list.parent = p_explicit_anonymous_function_parameter_list_ref;
			p_token.parent = p_explicit_anonymous_function_parameter_list_ref;
			p_explicit_anonymous_function_parameter.parent = p_explicit_anonymous_function_parameter_list_ref;
			Raise_explicit_anonymous_function_parameter_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, explicit_anonymous_function_parameter_list.production_kind.g_explicit_anonymous_function_parameter_list_2, p_explicit_anonymous_function_parameter_list_ref);
			return p_explicit_anonymous_function_parameter_list_ref;
		}
		#endregion
	};
}
