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
	// class associated with syntax rule type-parameters
	//

	[DataContract]
	public class	type_parameters : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-parameters
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-parameters
		{
			g_type_parameters_1 = 1,	// type-parameters-body

			g_type_parameters_2 = 2,	// type-parameters ',' type-parameters-body Left

		};
		#endregion
		#region production markers associated with the syntax rule type-parameters

		// markers associated with production: type-parameters -> type-parameters-body

		public enum production_marker_1 : ushort
		{
			m_type_parameters_body,
			final
		};

		// markers associated with production: type-parameters -> type-parameters ',' type-parameters-body Left

		public enum production_marker_2 : ushort
		{
			m_type_parameters,
			m_type_parameters_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-parameters

		// Constructor declaration(s) associated with production(s) of syntax rule type-parameters

		//
		// Constructor associated with the following production(s)
		// type-parameters -> type-parameters-body

		//

		public type_parameters (type_parameters_body p_type_parameters_body) : base ((uint) ProductionID._type_parameters_ID, (uint) production_kind.g_type_parameters_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_parameters_body = p_type_parameters_body;
		}

		//
		// Constructor associated with the following production(s)
		// type-parameters -> type-parameters ',' type-parameters-body Left

		//

		public type_parameters (type_parameters p_type_parameters, SyntaxTreeToken p_token, type_parameters_body p_type_parameters_body) : base ((uint) ProductionID._type_parameters_ID, (uint) production_kind.g_type_parameters_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_type_parameters = p_type_parameters;
			children[1] = m_comma = p_token;
			children[2] = m_type_parameters_body = p_type_parameters_body;
		}

		public type_parameters () { }

		// Copy constructor

		public type_parameters (type_parameters p_type_parameters) : base (p_type_parameters.id, p_type_parameters.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_parameters.appInfo;
			switch ((production_kind) p_type_parameters.kind)
			{
				case production_kind.g_type_parameters_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_parameters_body = (p_type_parameters.m_type_parameters_body != null) ? new type_parameters_body (p_type_parameters.m_type_parameters_body) : null) != null) m_type_parameters_body.parent = this;
					break;
				case production_kind.g_type_parameters_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_type_parameters = (p_type_parameters.m_type_parameters != null) ? new type_parameters (p_type_parameters.m_type_parameters) : null) != null) m_type_parameters.parent = this;
					if ((children [1] = m_comma = (p_type_parameters.m_comma != null) ? new SyntaxTreeToken (p_type_parameters.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_type_parameters_body = (p_type_parameters.m_type_parameters_body != null) ? new type_parameters_body (p_type_parameters.m_type_parameters_body) : null) != null) m_type_parameters_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_parameters" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_parameters (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_type_parameters_body?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-parameters

		// Content changing function(s) associated with production(s) of syntax rule type-parameters

		//
		// Content changing function associated with following production(s)
		// type-parameters -> type-parameters-body

		//

		public void change(type_parameters_body p_type_parameters_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameters_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_parameters_body = p_type_parameters_body;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-parameters -> type-parameters ',' type-parameters-body Left

		//

		public void change(type_parameters p_type_parameters, SyntaxTreeToken p_token, type_parameters_body p_type_parameters_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameters_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_type_parameters = p_type_parameters;
			children [1] = m_comma = p_token;
			children [2] = m_type_parameters_body = p_type_parameters_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-parameters
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_type_parameters_body != null) && node.m_type_parameters_body.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-parameters

		//
		// emit production tree node associated with any production of syntax rule type-parameters
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_type_parameters_1:
						// emit syntax tree node associated with production
						// type-parameters: type-parameters-body

						s += " " + node.m_type_parameters_body.Emit (depth - 1);
						break;
					case production_kind.g_type_parameters_2:
						// emit syntax tree node associated with production
						// type-parameters: type-parameters ',' type-parameters-body Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_type_parameters_body.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-parameters
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "type_parameters (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_type_parameters_1:
						// emit syntax tree node associated with production
						// type-parameters: type-parameters-body

						str += node.m_type_parameters_body.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_type_parameters_2:
						// emit syntax tree node associated with production
						// type-parameters: type-parameters ',' type-parameters-body Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_type_parameters_body.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-parameters

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameters with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					type_parameters.production_kind kind = (type_parameters.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case type_parameters.production_kind.g_type_parameters_1:
							// traverse syntax tree node associated with production
							// type-parameters: type-parameters-body

							node.m_type_parameters_body.Visit (visitor, appData);
							break;
						case type_parameters.production_kind.g_type_parameters_2:
							// traverse syntax tree node associated with production
							// type-parameters: type-parameters ',' type-parameters-body Left

							node.m_comma.Visit (visitor, appData);
							node.m_type_parameters_body.Visit (visitor, appData);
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
			for (type_parameters node = this; node != null; node = node.m_type_parameters)
			{
				node.parent = parent;
				node.m_type_parameters_body?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule type-parameters
		//

		public void _init ()
		{
			m_type_parameters_body = null;
			m_type_parameters = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (type_parameters p_type_parameters, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<type_parameters> stack = new Stack<type_parameters> ();
			type_parameters p_type_parameters;
			for (p_type_parameters = this; p_type_parameters != null; p_type_parameters = p_type_parameters.m_type_parameters)
				stack.Push (p_type_parameters);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-parameters

		// counter of all nodes associated with syntax rule type-parameters
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-parameters
		[DataMember (Name = "m_type_parameters_body")] public type_parameters_body m_type_parameters_body { get; private set; }
		[DataMember (Name = "m_type_parameters")] public type_parameters m_type_parameters { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-parameters

		// delegate function (callback) prototype associated with syntax rule type-parameters
		public delegate bool type_parameters_Callback (SyntaxTreeCallbackReason reason, type_parameters.production_kind kind, type_parameters p_type_parameters);

		// event associated with syntax rule type-parameters
		public event type_parameters_Callback type_parameters_Event;

		// event trigger associated with syntax rule type-parameters
		public bool Raise_type_parameters_Event (SyntaxTreeCallbackReason reason, type_parameters.production_kind kind, type_parameters p_type_parameters)
		{
			bool? status = type_parameters_Event?.Invoke (reason, kind, p_type_parameters);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-parameters
		//
		// traverse syntax tree node associated with any production of syntax rule type-parameters
		//

		public void Traverse (type_parameters p_type_parameters)
		{
			if (p_type_parameters.isLocked())
				return;
			if (Raise_type_parameters_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (type_parameters.production_kind) p_type_parameters.kind, p_type_parameters))
				p_type_parameters.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					type_parameters.production_kind kind = (type_parameters.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_type_parameters_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case type_parameters.production_kind.g_type_parameters_1:
								// traverse syntax tree node associated with production
								// type-parameters: type-parameters-body

								if (Raise_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_type_parameters_body);
								node.turn_inc ();
								Raise_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case type_parameters.production_kind.g_type_parameters_2:
								// traverse syntax tree node associated with production
								// type-parameters: type-parameters ',' type-parameters-body Left

								if (Raise_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_type_parameters_body);
								node.turn_inc ();
								Raise_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_type_parameters_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_type_parameters_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (type_parameters.production_kind) p_type_parameters.kind, p_type_parameters);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameters
		//

		public void TraverseCommon (type_parameters p_type_parameters)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_type_parameters.kind, p_type_parameters))
				p_type_parameters.Iterate (null, (node, appData) =>
				{
					type_parameters.production_kind kind = (type_parameters.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case type_parameters.production_kind.g_type_parameters_1:
							// traverse syntax tree node associated with production
							// type-parameters: type-parameters-body

							TraverseCommon (node.m_type_parameters_body);
							break;
						case type_parameters.production_kind.g_type_parameters_2:
							// traverse syntax tree node associated with production
							// type-parameters: type-parameters ',' type-parameters-body Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_type_parameters_body);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_type_parameters.kind, p_type_parameters);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-parameters

		//
		// create syntax tree node associated with production
		// type-parameters: type-parameters-body

		//

		public type_parameters type_parameters_1 (type_parameters_body p_type_parameters_body)
		{
			type_parameters p_type_parameters_ref = new type_parameters(p_type_parameters_body);
			p_type_parameters_body.parent = p_type_parameters_ref;
			Raise_type_parameters_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameters.production_kind.g_type_parameters_1, p_type_parameters_ref);
			return p_type_parameters_ref;
		}

		//
		// create syntax tree node associated with production
		// type-parameters: type-parameters ',' type-parameters-body Left

		//

		public type_parameters type_parameters_2 (type_parameters p_type_parameters, SyntaxTreeToken p_token, type_parameters_body p_type_parameters_body)
		{
			type_parameters p_type_parameters_ref = new type_parameters(p_type_parameters, p_token, p_type_parameters_body);
			p_type_parameters.parent = p_type_parameters_ref;
			p_token.parent = p_type_parameters_ref;
			p_type_parameters_body.parent = p_type_parameters_ref;
			Raise_type_parameters_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameters.production_kind.g_type_parameters_2, p_type_parameters_ref);
			return p_type_parameters_ref;
		}
		#endregion
	};
}
