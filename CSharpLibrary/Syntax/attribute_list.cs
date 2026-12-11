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
	// class associated with syntax rule attribute-list
	//

	[DataContract]
	public class	attribute_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute-list
		{
			g_attribute_list_1 = 1,	// attribute

			g_attribute_list_2 = 2,	// attribute-list ',' attribute Left

		};
		#endregion
		#region production markers associated with the syntax rule attribute-list

		// markers associated with production: attribute-list -> attribute

		public enum production_marker_1 : ushort
		{
			m_attribute,
			final
		};

		// markers associated with production: attribute-list -> attribute-list ',' attribute Left

		public enum production_marker_2 : ushort
		{
			m_attribute_list,
			m_attribute,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute-list

		// Constructor declaration(s) associated with production(s) of syntax rule attribute-list

		//
		// Constructor associated with the following production(s)
		// attribute-list -> attribute

		//

		public attribute_list (attribute p_attribute) : base ((uint) ProductionID._attribute_list_ID, (uint) production_kind.g_attribute_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_attribute = p_attribute;
		}

		//
		// Constructor associated with the following production(s)
		// attribute-list -> attribute-list ',' attribute Left

		//

		public attribute_list (attribute_list p_attribute_list, SyntaxTreeToken p_token, attribute p_attribute) : base ((uint) ProductionID._attribute_list_ID, (uint) production_kind.g_attribute_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_attribute_list = p_attribute_list;
			children[1] = m_comma = p_token;
			children[2] = m_attribute = p_attribute;
		}

		public attribute_list () { }

		// Copy constructor

		public attribute_list (attribute_list p_attribute_list) : base (p_attribute_list.id, p_attribute_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute_list.appInfo;
			switch ((production_kind) p_attribute_list.kind)
			{
				case production_kind.g_attribute_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_attribute = (p_attribute_list.m_attribute != null) ? new attribute (p_attribute_list.m_attribute) : null) != null) m_attribute.parent = this;
					break;
				case production_kind.g_attribute_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_attribute_list = (p_attribute_list.m_attribute_list != null) ? new attribute_list (p_attribute_list.m_attribute_list) : null) != null) m_attribute_list.parent = this;
					if ((children [1] = m_comma = (p_attribute_list.m_comma != null) ? new SyntaxTreeToken (p_attribute_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_attribute = (p_attribute_list.m_attribute != null) ? new attribute (p_attribute_list.m_attribute) : null) != null) m_attribute.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_attribute?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute-list

		// Content changing function(s) associated with production(s) of syntax rule attribute-list

		//
		// Content changing function associated with following production(s)
		// attribute-list -> attribute

		//

		public void change(attribute p_attribute)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_attribute = p_attribute;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// attribute-list -> attribute-list ',' attribute Left

		//

		public void change(attribute_list p_attribute_list, SyntaxTreeToken p_token, attribute p_attribute)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_attribute_list = p_attribute_list;
			children [1] = m_comma = p_token;
			children [2] = m_attribute = p_attribute;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_attribute != null) && node.m_attribute.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute-list

		//
		// emit production tree node associated with any production of syntax rule attribute-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_attribute_list_1:
						// emit syntax tree node associated with production
						// attribute-list: attribute

						s += " " + node.m_attribute.Emit (depth - 1);
						break;
					case production_kind.g_attribute_list_2:
						// emit syntax tree node associated with production
						// attribute-list: attribute-list ',' attribute Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_attribute.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "attribute_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_attribute_list_1:
						// emit syntax tree node associated with production
						// attribute-list: attribute

						str += node.m_attribute.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_attribute_list_2:
						// emit syntax tree node associated with production
						// attribute-list: attribute-list ',' attribute Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_attribute.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					attribute_list.production_kind kind = (attribute_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case attribute_list.production_kind.g_attribute_list_1:
							// traverse syntax tree node associated with production
							// attribute-list: attribute

							node.m_attribute.Visit (visitor, appData);
							break;
						case attribute_list.production_kind.g_attribute_list_2:
							// traverse syntax tree node associated with production
							// attribute-list: attribute-list ',' attribute Left

							node.m_comma.Visit (visitor, appData);
							node.m_attribute.Visit (visitor, appData);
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
			for (attribute_list node = this; node != null; node = node.m_attribute_list)
			{
				node.parent = parent;
				node.m_attribute?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule attribute-list
		//

		public void _init ()
		{
			m_attribute = null;
			m_attribute_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (attribute_list p_attribute_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<attribute_list> stack = new Stack<attribute_list> ();
			attribute_list p_attribute_list;
			for (p_attribute_list = this; p_attribute_list != null; p_attribute_list = p_attribute_list.m_attribute_list)
				stack.Push (p_attribute_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute-list

		// counter of all nodes associated with syntax rule attribute-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute-list
		[DataMember (Name = "m_attribute")] public attribute m_attribute { get; private set; }
		[DataMember (Name = "m_attribute_list")] public attribute_list m_attribute_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute-list

		// delegate function (callback) prototype associated with syntax rule attribute-list
		public delegate bool attribute_list_Callback (SyntaxTreeCallbackReason reason, attribute_list.production_kind kind, attribute_list p_attribute_list);

		// event associated with syntax rule attribute-list
		public event attribute_list_Callback attribute_list_Event;

		// event trigger associated with syntax rule attribute-list
		public bool Raise_attribute_list_Event (SyntaxTreeCallbackReason reason, attribute_list.production_kind kind, attribute_list p_attribute_list)
		{
			bool? status = attribute_list_Event?.Invoke (reason, kind, p_attribute_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute-list
		//
		// traverse syntax tree node associated with any production of syntax rule attribute-list
		//

		public void Traverse (attribute_list p_attribute_list)
		{
			if (p_attribute_list.isLocked())
				return;
			if (Raise_attribute_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (attribute_list.production_kind) p_attribute_list.kind, p_attribute_list))
				p_attribute_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					attribute_list.production_kind kind = (attribute_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_attribute_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case attribute_list.production_kind.g_attribute_list_1:
								// traverse syntax tree node associated with production
								// attribute-list: attribute

								if (Raise_attribute_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_attribute);
								node.turn_inc ();
								Raise_attribute_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case attribute_list.production_kind.g_attribute_list_2:
								// traverse syntax tree node associated with production
								// attribute-list: attribute-list ',' attribute Left

								if (Raise_attribute_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_attribute_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_attribute);
								node.turn_inc ();
								Raise_attribute_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_attribute_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_attribute_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (attribute_list.production_kind) p_attribute_list.kind, p_attribute_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-list
		//

		public void TraverseCommon (attribute_list p_attribute_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_attribute_list.kind, p_attribute_list))
				p_attribute_list.Iterate (null, (node, appData) =>
				{
					attribute_list.production_kind kind = (attribute_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case attribute_list.production_kind.g_attribute_list_1:
							// traverse syntax tree node associated with production
							// attribute-list: attribute

							TraverseCommon (node.m_attribute);
							break;
						case attribute_list.production_kind.g_attribute_list_2:
							// traverse syntax tree node associated with production
							// attribute-list: attribute-list ',' attribute Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_attribute);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_attribute_list.kind, p_attribute_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute-list

		//
		// create syntax tree node associated with production
		// attribute-list: attribute

		//

		public attribute_list attribute_list_1 (attribute p_attribute)
		{
			attribute_list p_attribute_list_ref = new attribute_list(p_attribute);
			p_attribute.parent = p_attribute_list_ref;
			Raise_attribute_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_list.production_kind.g_attribute_list_1, p_attribute_list_ref);
			return p_attribute_list_ref;
		}

		//
		// create syntax tree node associated with production
		// attribute-list: attribute-list ',' attribute Left

		//

		public attribute_list attribute_list_2 (attribute_list p_attribute_list, SyntaxTreeToken p_token, attribute p_attribute)
		{
			attribute_list p_attribute_list_ref = new attribute_list(p_attribute_list, p_token, p_attribute);
			p_attribute_list.parent = p_attribute_list_ref;
			p_token.parent = p_attribute_list_ref;
			p_attribute.parent = p_attribute_list_ref;
			Raise_attribute_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_list.production_kind.g_attribute_list_2, p_attribute_list_ref);
			return p_attribute_list_ref;
		}
		#endregion
	};
}
