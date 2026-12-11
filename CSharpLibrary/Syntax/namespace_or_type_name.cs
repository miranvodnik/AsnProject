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
	// class associated with syntax rule namespace-or-type-name
	//

	[DataContract]
	public class	namespace_or_type_name : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule namespace-or-type-name
		public enum production_kind : ushort	// enumerated production(s) of syntax rule namespace-or-type-name
		{
			g_namespace_or_type_name_1 = 1,	// simple-name

			g_namespace_or_type_name_2 = 2,	// namespace-or-type-name '.' simple-name

			g_namespace_or_type_name_3 = 3,	// qualified-alias-member

		};
		#endregion
		#region production markers associated with the syntax rule namespace-or-type-name

		// markers associated with production: namespace-or-type-name -> simple-name

		public enum production_marker_1 : ushort
		{
			m_simple_name,
			final
		};

		// markers associated with production: namespace-or-type-name -> namespace-or-type-name '.' simple-name

		public enum production_marker_2 : ushort
		{
			m_namespace_or_type_name,
			m_simple_name,
			final
		};

		// markers associated with production: namespace-or-type-name -> qualified-alias-member

		public enum production_marker_3 : ushort
		{
			m_qualified_alias_member,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule namespace-or-type-name

		// Constructor declaration(s) associated with production(s) of syntax rule namespace-or-type-name

		//
		// Constructor associated with the following production(s)
		// namespace-or-type-name -> simple-name

		//

		public namespace_or_type_name (simple_name p_simple_name) : base ((uint) ProductionID._namespace_or_type_name_ID, (uint) production_kind.g_namespace_or_type_name_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_simple_name = p_simple_name;
		}

		//
		// Constructor associated with the following production(s)
		// namespace-or-type-name -> namespace-or-type-name '.' simple-name

		//

		public namespace_or_type_name (namespace_or_type_name p_namespace_or_type_name, SyntaxTreeToken p_token, simple_name p_simple_name) : base ((uint) ProductionID._namespace_or_type_name_ID, (uint) production_kind.g_namespace_or_type_name_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_namespace_or_type_name = p_namespace_or_type_name;
			children[1] = m_dot = p_token;
			children[2] = m_simple_name = p_simple_name;
		}

		//
		// Constructor associated with the following production(s)
		// namespace-or-type-name -> qualified-alias-member

		//

		public namespace_or_type_name (qualified_alias_member p_qualified_alias_member) : base ((uint) ProductionID._namespace_or_type_name_ID, (uint) production_kind.g_namespace_or_type_name_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_qualified_alias_member = p_qualified_alias_member;
		}

		public namespace_or_type_name () { }

		// Copy constructor

		public namespace_or_type_name (namespace_or_type_name p_namespace_or_type_name) : base (p_namespace_or_type_name.id, p_namespace_or_type_name.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_namespace_or_type_name.appInfo;
			switch ((production_kind) p_namespace_or_type_name.kind)
			{
				case production_kind.g_namespace_or_type_name_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_simple_name = (p_namespace_or_type_name.m_simple_name != null) ? new simple_name (p_namespace_or_type_name.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				case production_kind.g_namespace_or_type_name_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_namespace_or_type_name = (p_namespace_or_type_name.m_namespace_or_type_name != null) ? new namespace_or_type_name (p_namespace_or_type_name.m_namespace_or_type_name) : null) != null) m_namespace_or_type_name.parent = this;
					if ((children [1] = m_dot = (p_namespace_or_type_name.m_dot != null) ? new SyntaxTreeToken (p_namespace_or_type_name.m_dot) : null) != null) m_dot.parent = this;
					if ((children [2] = m_simple_name = (p_namespace_or_type_name.m_simple_name != null) ? new simple_name (p_namespace_or_type_name.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				case production_kind.g_namespace_or_type_name_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_qualified_alias_member = (p_namespace_or_type_name.m_qualified_alias_member != null) ? new qualified_alias_member (p_namespace_or_type_name.m_qualified_alias_member) : null) != null) m_qualified_alias_member.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "namespace_or_type_name" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new namespace_or_type_name (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_simple_name?.Dispose ();
				node.m_dot?.Dispose ();
				node.m_qualified_alias_member?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule namespace-or-type-name

		// Content changing function(s) associated with production(s) of syntax rule namespace-or-type-name

		//
		// Content changing function associated with following production(s)
		// namespace-or-type-name -> simple-name

		//

		public void change(simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_or_type_name_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// namespace-or-type-name -> namespace-or-type-name '.' simple-name

		//

		public void change(namespace_or_type_name p_namespace_or_type_name, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_or_type_name_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_namespace_or_type_name = p_namespace_or_type_name;
			children [1] = m_dot = p_token;
			children [2] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// namespace-or-type-name -> qualified-alias-member

		//

		public void change(qualified_alias_member p_qualified_alias_member)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_or_type_name_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_qualified_alias_member = p_qualified_alias_member;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule namespace-or-type-name
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_simple_name != null) && node.m_simple_name.checkInclusion (element) ||
					(node.m_dot != null) && node.m_dot.checkInclusion (element) ||
					(node.m_qualified_alias_member != null) && node.m_qualified_alias_member.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule namespace-or-type-name

		//
		// emit production tree node associated with any production of syntax rule namespace-or-type-name
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_namespace_or_type_name_1:
						// emit syntax tree node associated with production
						// namespace-or-type-name: simple-name

						s += " " + node.m_simple_name.Emit (depth - 1);
						break;
					case production_kind.g_namespace_or_type_name_2:
						// emit syntax tree node associated with production
						// namespace-or-type-name: namespace-or-type-name '.' simple-name

						s += " " + node.m_dot.Emit (depth - 1);
						s += " " + node.m_simple_name.Emit (depth - 1);
						break;
					case production_kind.g_namespace_or_type_name_3:
						// emit syntax tree node associated with production
						// namespace-or-type-name: qualified-alias-member

						s += " " + node.m_qualified_alias_member.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule namespace-or-type-name
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "namespace_or_type_name (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_namespace_or_type_name_1:
						// emit syntax tree node associated with production
						// namespace-or-type-name: simple-name

						str += node.m_simple_name.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_namespace_or_type_name_2:
						// emit syntax tree node associated with production
						// namespace-or-type-name: namespace-or-type-name '.' simple-name

						str += ' ';
						str += "dot";
						str += ' ';
						str += node.m_simple_name.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_namespace_or_type_name_3:
						// emit syntax tree node associated with production
						// namespace-or-type-name: qualified-alias-member

						str += node.m_qualified_alias_member.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule namespace-or-type-name

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-or-type-name with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					namespace_or_type_name.production_kind kind = (namespace_or_type_name.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case namespace_or_type_name.production_kind.g_namespace_or_type_name_1:
							// traverse syntax tree node associated with production
							// namespace-or-type-name: simple-name

							node.m_simple_name.Visit (visitor, appData);
							break;
						case namespace_or_type_name.production_kind.g_namespace_or_type_name_2:
							// traverse syntax tree node associated with production
							// namespace-or-type-name: namespace-or-type-name '.' simple-name

							node.m_dot.Visit (visitor, appData);
							node.m_simple_name.Visit (visitor, appData);
							break;
						case namespace_or_type_name.production_kind.g_namespace_or_type_name_3:
							// traverse syntax tree node associated with production
							// namespace-or-type-name: qualified-alias-member

							node.m_qualified_alias_member.Visit (visitor, appData);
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
			for (namespace_or_type_name node = this; node != null; node = node.m_namespace_or_type_name)
			{
				node.parent = parent;
				node.m_simple_name?.reparent (parent);
				node.m_dot?.reparent (parent);
				node.m_qualified_alias_member?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule namespace-or-type-name
		//

		public void _init ()
		{
			m_simple_name = null;
			m_namespace_or_type_name = null;
			m_dot = null;
			m_qualified_alias_member = null;
		}

		public delegate object IteratorDelegate (namespace_or_type_name p_namespace_or_type_name, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<namespace_or_type_name> stack = new Stack<namespace_or_type_name> ();
			namespace_or_type_name p_namespace_or_type_name;
			for (p_namespace_or_type_name = this; p_namespace_or_type_name != null; p_namespace_or_type_name = p_namespace_or_type_name.m_namespace_or_type_name)
				stack.Push (p_namespace_or_type_name);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule namespace-or-type-name

		// counter of all nodes associated with syntax rule namespace-or-type-name
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule namespace-or-type-name
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		[DataMember (Name = "m_namespace_or_type_name")] public namespace_or_type_name m_namespace_or_type_name { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		[DataMember (Name = "m_qualified_alias_member")] public qualified_alias_member m_qualified_alias_member { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule namespace-or-type-name

		// delegate function (callback) prototype associated with syntax rule namespace-or-type-name
		public delegate bool namespace_or_type_name_Callback (SyntaxTreeCallbackReason reason, namespace_or_type_name.production_kind kind, namespace_or_type_name p_namespace_or_type_name);

		// event associated with syntax rule namespace-or-type-name
		public event namespace_or_type_name_Callback namespace_or_type_name_Event;

		// event trigger associated with syntax rule namespace-or-type-name
		public bool Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason reason, namespace_or_type_name.production_kind kind, namespace_or_type_name p_namespace_or_type_name)
		{
			bool? status = namespace_or_type_name_Event?.Invoke (reason, kind, p_namespace_or_type_name);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule namespace-or-type-name
		//
		// traverse syntax tree node associated with any production of syntax rule namespace-or-type-name
		//

		public void Traverse (namespace_or_type_name p_namespace_or_type_name)
		{
			if (p_namespace_or_type_name.isLocked())
				return;
			if (Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (namespace_or_type_name.production_kind) p_namespace_or_type_name.kind, p_namespace_or_type_name))
				p_namespace_or_type_name.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					namespace_or_type_name.production_kind kind = (namespace_or_type_name.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case namespace_or_type_name.production_kind.g_namespace_or_type_name_1:
								// traverse syntax tree node associated with production
								// namespace-or-type-name: simple-name

								if (Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_simple_name);
								node.turn_inc ();
								Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case namespace_or_type_name.production_kind.g_namespace_or_type_name_2:
								// traverse syntax tree node associated with production
								// namespace-or-type-name: namespace-or-type-name '.' simple-name

								if (Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_simple_name);
								node.turn_inc ();
								Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case namespace_or_type_name.production_kind.g_namespace_or_type_name_3:
								// traverse syntax tree node associated with production
								// namespace-or-type-name: qualified-alias-member

								if (Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_qualified_alias_member);
								node.turn_inc ();
								Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (namespace_or_type_name.production_kind) p_namespace_or_type_name.kind, p_namespace_or_type_name);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-or-type-name
		//

		public void TraverseCommon (namespace_or_type_name p_namespace_or_type_name)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_namespace_or_type_name.kind, p_namespace_or_type_name))
				p_namespace_or_type_name.Iterate (null, (node, appData) =>
				{
					namespace_or_type_name.production_kind kind = (namespace_or_type_name.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case namespace_or_type_name.production_kind.g_namespace_or_type_name_1:
							// traverse syntax tree node associated with production
							// namespace-or-type-name: simple-name

							TraverseCommon (node.m_simple_name);
							break;
						case namespace_or_type_name.production_kind.g_namespace_or_type_name_2:
							// traverse syntax tree node associated with production
							// namespace-or-type-name: namespace-or-type-name '.' simple-name

							TraverseCommon (node.m_dot);
							TraverseCommon (node.m_simple_name);
							break;
						case namespace_or_type_name.production_kind.g_namespace_or_type_name_3:
							// traverse syntax tree node associated with production
							// namespace-or-type-name: qualified-alias-member

							TraverseCommon (node.m_qualified_alias_member);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_namespace_or_type_name.kind, p_namespace_or_type_name);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule namespace-or-type-name

		//
		// create syntax tree node associated with production
		// namespace-or-type-name: simple-name

		//

		public namespace_or_type_name namespace_or_type_name_1 (simple_name p_simple_name)
		{
			namespace_or_type_name p_namespace_or_type_name_ref = new namespace_or_type_name(p_simple_name);
			p_simple_name.parent = p_namespace_or_type_name_ref;
			Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_or_type_name.production_kind.g_namespace_or_type_name_1, p_namespace_or_type_name_ref);
			return p_namespace_or_type_name_ref;
		}

		//
		// create syntax tree node associated with production
		// namespace-or-type-name: namespace-or-type-name '.' simple-name

		//

		public namespace_or_type_name namespace_or_type_name_2 (namespace_or_type_name p_namespace_or_type_name, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			namespace_or_type_name p_namespace_or_type_name_ref = new namespace_or_type_name(p_namespace_or_type_name, p_token, p_simple_name);
			p_namespace_or_type_name.parent = p_namespace_or_type_name_ref;
			p_token.parent = p_namespace_or_type_name_ref;
			p_simple_name.parent = p_namespace_or_type_name_ref;
			Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_or_type_name.production_kind.g_namespace_or_type_name_2, p_namespace_or_type_name_ref);
			return p_namespace_or_type_name_ref;
		}

		//
		// create syntax tree node associated with production
		// namespace-or-type-name: qualified-alias-member

		//

		public namespace_or_type_name namespace_or_type_name_3 (qualified_alias_member p_qualified_alias_member)
		{
			namespace_or_type_name p_namespace_or_type_name_ref = new namespace_or_type_name(p_qualified_alias_member);
			p_qualified_alias_member.parent = p_namespace_or_type_name_ref;
			Raise_namespace_or_type_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_or_type_name.production_kind.g_namespace_or_type_name_3, p_namespace_or_type_name_ref);
			return p_namespace_or_type_name_ref;
		}
		#endregion
	};
}
